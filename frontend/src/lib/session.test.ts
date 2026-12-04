import axios, { AxiosError } from 'axios';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import {
  __resetSessionForTests,
  type AuthResponse,
  clearSession,
  expireSession,
  getAccessToken,
  getServerSessionSnapshot,
  getSessionSnapshot,
  isAccessTokenExpiring,
  onSessionExpired,
  refreshSession,
  setSession,
  subscribe,
} from '@/lib/session';
import { authResponse, httpError } from '@/test/auth';

beforeEach(() => {
  __resetSessionForTests();
});

afterEach(() => {
  vi.restoreAllMocks();
  vi.unstubAllGlobals();
  vi.useRealTimers();
});

describe('session store', () => {
  it('starts unknown and matches the server snapshot', () => {
    expect(getSessionSnapshot()).toEqual({ status: 'unknown', user: null });
    expect(getSessionSnapshot()).toBe(getServerSessionSnapshot());
    expect(getAccessToken()).toBeNull();
  });

  it('sets, reads and clears the session', () => {
    setSession(authResponse('tok-1'));
    expect(getAccessToken()).toBe('tok-1');
    expect(getSessionSnapshot()).toEqual({
      status: 'authenticated',
      user: { email: 'ali@example.com', fullName: 'Ali Test' },
    });

    clearSession();
    expect(getAccessToken()).toBeNull();
    expect(getSessionSnapshot()).toEqual({ status: 'anonymous', user: null });
  });

  it('keeps the snapshot reference stable between reads', () => {
    setSession(authResponse('tok-1'));
    expect(getSessionSnapshot()).toBe(getSessionSnapshot());
  });

  it('notifies subscribers on change and stops after unsubscribe', () => {
    const listener = vi.fn();
    const unsubscribe = subscribe(listener);

    setSession(authResponse('tok-1'));
    clearSession();
    clearSession(); // already anonymous: no extra notification
    expect(listener).toHaveBeenCalledTimes(2);

    unsubscribe();
    setSession(authResponse('tok-2'));
    expect(listener).toHaveBeenCalledTimes(2);
  });

  it('never stores tokens in web storage', () => {
    setSession(authResponse('tok-1'));
    expect(JSON.stringify({ ...localStorage })).not.toContain('tok-1');
    expect(JSON.stringify({ ...sessionStorage })).not.toContain('tok-1');
  });

  it('removes the legacy localStorage token and user on load', async () => {
    localStorage.setItem('token', 'legacy-jwt');
    localStorage.setItem('user', '{"email":"x"}');
    localStorage.setItem('unrelated', 'keep');

    vi.resetModules();
    await import('@/lib/session');

    expect(localStorage.getItem('token')).toBeNull();
    expect(localStorage.getItem('user')).toBeNull();
    expect(localStorage.getItem('unrelated')).toBe('keep');
    localStorage.clear();
  });

  it('expireSession clears the session and notifies expired listeners', () => {
    const expired = vi.fn();
    onSessionExpired(expired);
    setSession(authResponse('tok-1'));

    expireSession();

    expect(getAccessToken()).toBeNull();
    expect(expired).toHaveBeenCalledTimes(1);
  });

  it('treats an expiry without a zone designator as UTC', () => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-01-01T12:00:00Z'));
    setSession({ ...authResponse('tok'), accessTokenExpiresAt: '2026-01-01T12:01:00' });

    vi.setSystemTime(new Date('2026-01-01T12:00:40Z'));
    expect(isAccessTokenExpiring()).toBe(true);
  });
});

describe('isAccessTokenExpiring', () => {
  beforeEach(() => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-01-01T12:00:00Z'));
  });

  it('is false without a token', () => {
    expect(isAccessTokenExpiring()).toBe(false);
  });

  it('is true once the token is within 30s of expiry', () => {
    setSession(authResponse('tok', 15 * 60_000));
    expect(isAccessTokenExpiring()).toBe(false);

    vi.setSystemTime(new Date('2026-01-01T12:14:40Z'));
    expect(isAccessTokenExpiring()).toBe(true);
  });

  it('ignores a token that was received moments ago (clock skew guard)', () => {
    setSession(authResponse('tok', -60_000)); // already "expired" by the local clock
    expect(isAccessTokenExpiring()).toBe(false);
  });
});

describe('refreshSession', () => {
  it('posts to /auth/refresh with credentials and stores the new session', async () => {
    const post = vi.spyOn(axios, 'post').mockResolvedValue({ data: authResponse('fresh') });

    await expect(refreshSession()).resolves.toBe('fresh');

    expect(post).toHaveBeenCalledTimes(1);
    const [url, body, config] = post.mock.calls[0];
    expect(url).toBe('/auth/refresh');
    expect(body).toBeUndefined();
    expect(config).toMatchObject({ baseURL: '/api', withCredentials: true });
    expect(config?.headers).toBeUndefined(); // never X-Client: mobile from the web
    expect(getAccessToken()).toBe('fresh');
    expect(getSessionSnapshot().user?.email).toBe('ali@example.com');
  });

  it('is single-flight: concurrent callers share one request', async () => {
    let resolve!: (value: { data: AuthResponse }) => void;
    const post = vi
      .spyOn(axios, 'post')
      .mockReturnValue(new Promise((r) => { resolve = r; }));

    const first = refreshSession();
    const second = refreshSession();
    expect(second).toBe(first);
    resolve({ data: authResponse('shared') });

    await expect(Promise.all([first, second])).resolves.toEqual(['shared', 'shared']);
    expect(post).toHaveBeenCalledTimes(1);

    // Once settled, a later call starts a new request.
    post.mockResolvedValue({ data: authResponse('next') });
    await expect(refreshSession()).resolves.toBe('next');
    expect(post).toHaveBeenCalledTimes(2);
  });

  it('clears the session on 401', async () => {
    setSession(authResponse('old'));
    vi.spyOn(axios, 'post').mockRejectedValue(httpError(401));

    await expect(refreshSession()).resolves.toBeNull();

    expect(getAccessToken()).toBeNull();
    expect(getSessionSnapshot().status).toBe('anonymous');
  });

  it('ends bootstrap as anonymous on a network error', async () => {
    vi.spyOn(axios, 'post').mockRejectedValue(new AxiosError('Network Error', 'ERR_NETWORK'));

    await expect(refreshSession()).resolves.toBeNull();
    expect(getSessionSnapshot().status).toBe('anonymous');
  });

  it('keeps an existing session on a transient network error', async () => {
    setSession(authResponse('still-valid'));
    vi.spyOn(axios, 'post').mockRejectedValue(new AxiosError('Network Error', 'ERR_NETWORK'));

    await expect(refreshSession()).resolves.toBeNull();
    expect(getAccessToken()).toBe('still-valid');
  });

  it('discards a refresh result that arrives after logout', async () => {
    let resolve!: (value: { data: AuthResponse }) => void;
    vi.spyOn(axios, 'post').mockReturnValue(new Promise((r) => { resolve = r; }));

    const pending = refreshSession();
    clearSession(); // user logged out meanwhile
    resolve({ data: authResponse('late') });

    await expect(pending).resolves.toBeNull();
    expect(getAccessToken()).toBeNull();
    expect(getSessionSnapshot().status).toBe('anonymous');
  });

  it('serializes across tabs with the Web Locks API when available', async () => {
    const request = vi.fn((_name: string, cb: () => Promise<unknown>) => cb());
    vi.stubGlobal('navigator', { ...navigator, locks: { request } });
    vi.spyOn(axios, 'post').mockResolvedValue({ data: authResponse('locked') });

    await expect(refreshSession()).resolves.toBe('locked');
    expect(request).toHaveBeenCalledWith('chronic-refresh', expect.any(Function));
  });
});
