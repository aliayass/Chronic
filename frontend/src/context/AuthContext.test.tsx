import axios from 'axios';
import { act, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { renderToString } from 'react-dom/server';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthProvider, useAuth } from '@/context/AuthContext';
import api from '@/lib/api';
import {
  __resetSessionForTests,
  expireSession,
  getAccessToken,
  setSession,
} from '@/lib/session';
import { authResponse, httpError } from '@/test/auth';

const router = vi.hoisted(() => ({ push: vi.fn(), replace: vi.fn(), refresh: vi.fn() }));
vi.mock('next/navigation', () => ({ useRouter: () => router }));

function Probe() {
  const { user, loading, login, logout } = useAuth();
  return (
    <div>
      <p data-testid="state">{loading ? 'loading' : user ? `user:${user.email}` : 'anonymous'}</p>
      <button onClick={() => login(authResponse('from-login'))}>login</button>
      <button onClick={logout}>logout</button>
    </div>
  );
}

const renderAuth = () =>
  render(
    <AuthProvider>
      <Probe />
    </AuthProvider>,
  );

const state = () => screen.getByTestId('state').textContent;

beforeEach(() => {
  __resetSessionForTests();
  router.push.mockReset();
});

afterEach(() => {
  vi.restoreAllMocks();
});

describe('AuthProvider bootstrap', () => {
  it('is loading, then exposes the user after a successful refresh', async () => {
    let resolve!: (value: { data: ReturnType<typeof authResponse> }) => void;
    const post = vi.spyOn(axios, 'post').mockReturnValue(new Promise((r) => { resolve = r; }));

    renderAuth();
    expect(state()).toBe('loading');
    expect(post).toHaveBeenCalledWith('/auth/refresh', undefined, expect.objectContaining({ withCredentials: true }));

    await act(async () => resolve({ data: authResponse('boot') }));

    expect(state()).toBe('user:ali@example.com');
    expect(getAccessToken()).toBe('boot');
    expect(router.push).not.toHaveBeenCalled();
  });

  it('is loading, then anonymous after a failed refresh', async () => {
    vi.spyOn(axios, 'post').mockRejectedValue(httpError(401));

    renderAuth();
    expect(state()).toBe('loading');

    await waitFor(() => expect(state()).toBe('anonymous'));
    expect(getAccessToken()).toBeNull();
  });

  it('renders the loading state on the server even if a session exists (no hydration mismatch)', () => {
    setSession(authResponse('tok'));
    const html = renderToString(
      <AuthProvider>
        <Probe />
      </AuthProvider>,
    );
    expect(html).toContain('loading');
  });

  it('removes legacy localStorage tokens on mount', async () => {
    localStorage.setItem('token', 'legacy');
    localStorage.setItem('user', '{}');
    vi.spyOn(axios, 'post').mockRejectedValue(httpError(401));

    renderAuth();

    expect(localStorage.getItem('token')).toBeNull();
    expect(localStorage.getItem('user')).toBeNull();
    await waitFor(() => expect(state()).toBe('anonymous'));
  });
});

describe('AuthProvider actions', () => {
  beforeEach(() => {
    vi.spyOn(axios, 'post').mockRejectedValue(httpError(401)); // bootstrap: no cookie
  });

  it('login stores the session in memory and goes to the dashboard', async () => {
    renderAuth();
    await waitFor(() => expect(state()).toBe('anonymous'));

    await userEvent.click(screen.getByText('login'));

    expect(state()).toBe('user:ali@example.com');
    expect(getAccessToken()).toBe('from-login');
    expect(localStorage.getItem('token')).toBeNull();
    expect(router.push).toHaveBeenCalledWith('/dashboard');
  });

  it('logout revokes the cookie, clears the session and broadcasts to other tabs', async () => {
    const logoutCall = vi.spyOn(api, 'post').mockResolvedValue({ status: 204 });
    const other = new BroadcastChannel('chronic-auth');
    const received = vi.fn();
    other.onmessage = (e) => received(e.data);

    renderAuth();
    await waitFor(() => expect(state()).toBe('anonymous'));
    act(() => setSession(authResponse('tok')));

    await userEvent.click(screen.getByText('logout'));

    expect(logoutCall).toHaveBeenCalledWith('/auth/logout');
    expect(getAccessToken()).toBeNull();
    expect(state()).toBe('anonymous');
    expect(router.push).toHaveBeenCalledWith('/login');
    await waitFor(() => expect(received).toHaveBeenCalledWith({ type: 'logout' }));
    other.close();
  });

  it('logout still clears the session when the request fails', async () => {
    vi.spyOn(api, 'post').mockRejectedValue(new Error('offline'));

    renderAuth();
    await waitFor(() => expect(state()).toBe('anonymous'));
    act(() => setSession(authResponse('tok')));

    await userEvent.click(screen.getByText('logout'));

    expect(getAccessToken()).toBeNull();
    expect(router.push).toHaveBeenCalledWith('/login');
  });

  it('clears the session and goes to /login when another tab logs out', async () => {
    renderAuth();
    await waitFor(() => expect(state()).toBe('anonymous'));
    act(() => setSession(authResponse('tok')));

    const other = new BroadcastChannel('chronic-auth');
    other.postMessage({ type: 'logout' });

    await waitFor(() => expect(state()).toBe('anonymous'));
    expect(getAccessToken()).toBeNull();
    expect(router.push).toHaveBeenCalledWith('/login');
    other.close();
  });

  it('routes to /login when an API call reports the session expired', async () => {
    renderAuth();
    await waitFor(() => expect(state()).toBe('anonymous'));
    act(() => setSession(authResponse('tok')));

    act(() => expireSession());

    expect(state()).toBe('anonymous');
    expect(router.push).toHaveBeenCalledWith('/login');
  });
});
