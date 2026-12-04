import axios, { type AxiosAdapter, type InternalAxiosRequestConfig } from 'axios';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import api, { getApiErrorMessage } from '@/lib/api';
import {
  __resetSessionForTests,
  getAccessToken,
  getSessionSnapshot,
  onSessionExpired,
  setSession,
} from '@/lib/session';
import { authResponse, httpError } from '@/test/auth';

const originalAdapter = api.defaults.adapter;

/** Records each request's URL and Authorization header; answers via `respond`. */
function installAdapter(respond: (config: InternalAxiosRequestConfig) => number) {
  const calls: { url?: string; auth: unknown }[] = [];
  const adapter: AxiosAdapter = async (config) => {
    calls.push({ url: config.url, auth: config.headers.get('Authorization') });
    const status = respond(config);
    if (status >= 400) throw httpError(status, config);
    return { data: { ok: true }, status, statusText: 'OK', headers: {}, config };
  };
  api.defaults.adapter = adapter;
  return calls;
}

const okForBearer = (token: string) => (config: InternalAxiosRequestConfig) =>
  config.headers.get('Authorization') === `Bearer ${token}` ? 200 : 401;

let expired: ReturnType<typeof vi.fn<() => void>>;

beforeEach(() => {
  __resetSessionForTests();
  expired = vi.fn();
  onSessionExpired(expired);
});

afterEach(() => {
  api.defaults.adapter = originalAdapter;
  vi.restoreAllMocks();
  vi.useRealTimers();
});

describe('api instance', () => {
  it('sends cookies (withCredentials) and attaches the in-memory bearer token', async () => {
    setSession(authResponse('tok-1'));
    const calls = installAdapter(() => 200);

    await api.get('/notes');

    expect(api.defaults.withCredentials).toBe(true);
    expect(calls).toEqual([{ url: '/notes', auth: 'Bearer tok-1' }]);
  });
});

describe('401 handling', () => {
  it('refreshes and retries the request once with the new bearer', async () => {
    setSession(authResponse('old'));
    const refresh = vi.spyOn(axios, 'post').mockResolvedValue({ data: authResponse('new') });
    const calls = installAdapter(okForBearer('new'));

    const res = await api.get('/notes');

    expect(res.data).toEqual({ ok: true });
    expect(refresh).toHaveBeenCalledTimes(1);
    expect(calls).toEqual([
      { url: '/notes', auth: 'Bearer old' },
      { url: '/notes', auth: 'Bearer new' },
    ]);
    expect(getAccessToken()).toBe('new');
    expect(expired).not.toHaveBeenCalled();
  });

  it('shares one refresh between concurrent 401s', async () => {
    setSession(authResponse('old'));
    const refresh = vi.spyOn(axios, 'post').mockResolvedValue({ data: authResponse('new') });
    installAdapter(okForBearer('new'));

    await Promise.all([api.get('/notes'), api.get('/tasks'), api.get('/projects')]);

    expect(refresh).toHaveBeenCalledTimes(1);
  });

  it('clears the session and signals expiry when the refresh fails', async () => {
    setSession(authResponse('old'));
    const refresh = vi.spyOn(axios, 'post').mockRejectedValue(httpError(401));
    const calls = installAdapter(() => 401);

    await expect(api.get('/notes')).rejects.toMatchObject({ response: { status: 401 } });

    expect(refresh).toHaveBeenCalledTimes(1);
    expect(calls).toHaveLength(1);
    expect(getAccessToken()).toBeNull();
    expect(getSessionSnapshot().status).toBe('anonymous');
    expect(expired).toHaveBeenCalledTimes(1);
  });

  it('does not loop when the retried request is rejected again', async () => {
    setSession(authResponse('old'));
    const refresh = vi.spyOn(axios, 'post').mockResolvedValue({ data: authResponse('new') });
    const calls = installAdapter(() => 401);

    await expect(api.get('/notes')).rejects.toMatchObject({ response: { status: 401 } });

    expect(refresh).toHaveBeenCalledTimes(1);
    expect(calls).toHaveLength(2);
    expect(expired).toHaveBeenCalledTimes(1);
    expect(getAccessToken()).toBeNull();
  });

  it.each(['/auth/login', '/auth/register', '/auth/logout', '/auth/forgot-password'])(
    'does not refresh or retry a 401 from %s',
    async (url) => {
      setSession(authResponse('tok'));
      const refresh = vi.spyOn(axios, 'post');
      const calls = installAdapter(() => 401);

      await expect(api.post(url, {})).rejects.toMatchObject({ response: { status: 401 } });

      expect(refresh).not.toHaveBeenCalled();
      expect(calls).toHaveLength(1);
      expect(expired).not.toHaveBeenCalled();
      expect(getAccessToken()).toBe('tok');
    },
  );

  it('passes non-401 errors through untouched', async () => {
    setSession(authResponse('tok'));
    const refresh = vi.spyOn(axios, 'post');
    installAdapter(() => 500);

    await expect(api.get('/notes')).rejects.toMatchObject({ response: { status: 500 } });
    expect(refresh).not.toHaveBeenCalled();
    expect(expired).not.toHaveBeenCalled();
  });
});

describe('request-time refresh', () => {
  it('waits for the bootstrap refresh before the first request', async () => {
    const refresh = vi.spyOn(axios, 'post').mockResolvedValue({ data: authResponse('boot') });
    const calls = installAdapter(() => 200);

    await api.get('/notes');

    expect(refresh).toHaveBeenCalledTimes(1);
    expect(calls).toEqual([{ url: '/notes', auth: 'Bearer boot' }]);
  });

  it('does not refresh before /auth/* calls', async () => {
    const refresh = vi.spyOn(axios, 'post');
    const calls = installAdapter(() => 200);

    await api.post('/auth/login', {});

    expect(refresh).not.toHaveBeenCalled();
    expect(calls[0].auth).toBeUndefined();
  });

  it('renews a token that expires within 30 seconds', async () => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-01-01T12:00:00Z'));
    setSession(authResponse('old', 15 * 60_000));
    vi.setSystemTime(new Date('2026-01-01T12:14:45Z'));

    const refresh = vi.spyOn(axios, 'post').mockResolvedValue({ data: authResponse('new') });
    const calls = installAdapter(() => 200);

    await api.get('/notes');

    expect(refresh).toHaveBeenCalledTimes(1);
    expect(calls).toEqual([{ url: '/notes', auth: 'Bearer new' }]);
  });
});

describe('getApiErrorMessage', () => {
  it('prefers the backend message/error and falls back otherwise', () => {
    expect(getApiErrorMessage(httpError(401), 'yedek')).toBe(
      'Oturum süresi doldu. Lütfen tekrar giriş yapın.',
    );
    expect(getApiErrorMessage(new Error('x'), 'yedek')).toBe('yedek');
  });
});
