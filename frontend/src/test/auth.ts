import { AxiosError, AxiosHeaders, type AxiosResponse, type InternalAxiosRequestConfig } from 'axios';
import type { AuthResponse } from '@/lib/session';

/** An /auth/login|refresh response body as the backend returns it. */
export function authResponse(token: string, expiresInMs = 15 * 60_000): AuthResponse {
  return {
    accessToken: token,
    accessTokenExpiresAt: new Date(Date.now() + expiresInMs).toISOString(),
    refreshToken: null,
    email: 'ali@example.com',
    fullName: 'Ali Test',
  };
}

/** An AxiosError carrying an HTTP response with the given status. */
export function httpError(status: number, config?: InternalAxiosRequestConfig) {
  const response = {
    status,
    statusText: String(status),
    data: { status, title: 'Yetkisiz', detail: 'Oturum süresi doldu. Lütfen tekrar giriş yapın.', traceId: 't' },
    headers: {},
    config: config ?? { headers: new AxiosHeaders() },
  } as AxiosResponse;
  return new AxiosError('fail', 'ERR_BAD_REQUEST', config, undefined, response);
}
