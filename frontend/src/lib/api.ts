import axios, { type InternalAxiosRequestConfig } from 'axios';
import {
  API_BASE_URL,
  expireSession,
  getAccessToken,
  getSessionSnapshot,
  isAccessTokenExpiring,
  refreshSession,
} from './session';

type RetryableConfig = InternalAxiosRequestConfig & { _retry?: boolean };

const api = axios.create({
  baseURL: API_BASE_URL,
  // Same-origin via the Next rewrite; lets /auth/login, /auth/logout set and clear the cookie.
  withCredentials: true,
});

/** /auth/* endpoints (login, refresh, logout, ...) never trigger a refresh or a retry. */
const isAuthUrl = (url: string | undefined) => /(^|\/)auth\//i.test(url ?? '');

const bearer = (token: string) => `Bearer ${token}`;

api.interceptors.request.use(async (config) => {
  if (typeof window !== 'undefined' && !isAuthUrl(config.url)) {
    // Wait for the initial (bootstrap) refresh, or renew a token that is about to expire.
    if (getSessionSnapshot().status === 'unknown' || isAccessTokenExpiring()) {
      await refreshSession();
    }
  }
  const token = getAccessToken();
  if (token) {
    config.headers.Authorization = bearer(token);
  }
  return config;
});

api.interceptors.response.use(
  (response) => response,
  async (error) => {
    const config = error?.config as RetryableConfig | undefined;
    if (
      typeof window === 'undefined' ||
      error?.response?.status !== 401 ||
      !config ||
      isAuthUrl(config.url)
    ) {
      return Promise.reject(error);
    }

    if (!config._retry) {
      config._retry = true;
      const current = getAccessToken();
      // Another request may already have renewed the token while this one was in flight.
      const token =
        current && config.headers.Authorization !== bearer(current) ? current : await refreshSession();
      if (token) {
        config.headers.Authorization = bearer(token);
        return api(config);
      }
    }

    // Refresh failed (or the retried request was rejected again): the session is over.
    // AuthContext listens for this and routes to /login.
    expireSession();
    return Promise.reject(error);
  }
);

export default api;

/** Extracts the backend's error message (`message` or `error`) from a failed request. */
export function getApiErrorMessage(err: unknown, fallback: string): string {
  if (axios.isAxiosError<{ message?: string; error?: string }>(err)) {
    return err.response?.data?.message || err.response?.data?.error || fallback;
  }
  return fallback;
}
