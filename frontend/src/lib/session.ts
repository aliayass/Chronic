import axios from 'axios';

/**
 * In-memory web session.
 *
 * The short-lived access token lives only in this module (never in localStorage/sessionStorage),
 * so an XSS payload cannot lift a long-lived credential from storage. The long-lived refresh
 * token is an httpOnly cookie (`chronic_rt`, Path=/api/auth) that JavaScript cannot read; a new
 * access token is obtained with `POST /auth/refresh` on page load and whenever the current one
 * expires.
 */

export const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL || '/api';

export interface SessionUser {
  email: string;
  fullName: string;
}

/** Response body of /auth/login, /auth/register and /auth/refresh. */
export interface AuthResponse {
  accessToken: string;
  accessTokenExpiresAt: string;
  refreshToken?: string | null;
  email: string;
  fullName: string;
}

/**
 * `unknown`: not yet bootstrapped (server render, hydration, first refresh in flight).
 * `authenticated` / `anonymous`: the outcome is known.
 */
export type SessionStatus = 'unknown' | 'authenticated' | 'anonymous';

export interface SessionSnapshot {
  status: SessionStatus;
  user: SessionUser | null;
}

const UNKNOWN_SNAPSHOT: SessionSnapshot = Object.freeze({ status: 'unknown', user: null });
const ANONYMOUS_SNAPSHOT: SessionSnapshot = Object.freeze({ status: 'anonymous', user: null });

let snapshot: SessionSnapshot = UNKNOWN_SNAPSHOT;
let accessToken: string | null = null;
let expiresAt: number | null = null; // epoch ms, null when unknown
let receivedAt = 0; // epoch ms (local clock) when the current token was stored
// Bumped by clearSession so a refresh that was already in flight cannot resurrect the session.
let epoch = 0;

const listeners = new Set<() => void>();
const expiredListeners = new Set<() => void>();

const notify = () => listeners.forEach((l) => l());

const LEGACY_KEYS = ['token', 'user'];

/** One-time cleanup of the JWT/user that older builds kept in localStorage. */
export function removeLegacyTokens(): void {
  if (typeof window === 'undefined') return;
  try {
    LEGACY_KEYS.forEach((key) => window.localStorage.removeItem(key));
  } catch {
    // Storage can be unavailable (privacy mode, sandboxed iframe) — nothing to clean then.
  }
}

removeLegacyTokens();

/** Parses an ISO timestamp; a value without a zone designator is treated as UTC. */
function parseExpiry(iso: string | undefined | null): number | null {
  if (!iso) return null;
  const hasZone = /(?:[zZ]|[+-]\d{2}:?\d{2})$/.test(iso);
  const ms = Date.parse(hasZone ? iso : `${iso}Z`);
  return Number.isNaN(ms) ? null : ms;
}

export function getAccessToken(): string | null {
  return accessToken;
}

export function getSessionSnapshot(): SessionSnapshot {
  return snapshot;
}

/** Snapshot used on the server and during hydration, so both renders agree ("loading"). */
export function getServerSessionSnapshot(): SessionSnapshot {
  return UNKNOWN_SNAPSHOT;
}

export function setSession(dto: AuthResponse): void {
  accessToken = dto.accessToken;
  expiresAt = parseExpiry(dto.accessTokenExpiresAt);
  receivedAt = Date.now();
  snapshot = { status: 'authenticated', user: { email: dto.email, fullName: dto.fullName } };
  notify();
}

/** Updates the signed-in user's display data (e.g. after a profile change) without touching the token. */
export function updateSessionUser(user: SessionUser): void {
  if (snapshot.status !== 'authenticated') return;
  snapshot = { status: 'authenticated', user };
  notify();
}

export function clearSession(): void {
  epoch += 1;
  accessToken = null;
  expiresAt = null;
  receivedAt = 0;
  if (snapshot !== ANONYMOUS_SNAPSHOT) {
    snapshot = ANONYMOUS_SNAPSHOT;
    notify();
  }
}

/** Subscribe to session changes (useSyncExternalStore-compatible). */
export function subscribe(listener: () => void): () => void {
  listeners.add(listener);
  return () => {
    listeners.delete(listener);
  };
}

/**
 * True when the current token expires within `withinMs`. A token received in the last
 * `withinMs` never counts as expiring, so a skewed client clock cannot cause a refresh storm.
 */
export function isAccessTokenExpiring(withinMs = 30_000): boolean {
  if (!accessToken || expiresAt === null) return false;
  const now = Date.now();
  if (now - receivedAt < withinMs) return false;
  return expiresAt - now < withinMs;
}

/** Register a callback for "the session expired and could not be renewed". */
export function onSessionExpired(listener: () => void): () => void {
  expiredListeners.add(listener);
  return () => {
    expiredListeners.delete(listener);
  };
}

/** Clears the session and tells the app (AuthContext routes to /login). */
export function expireSession(): void {
  clearSession();
  expiredListeners.forEach((l) => l());
}

let inflight: Promise<string | null> | null = null;

async function requestRefresh(): Promise<string | null> {
  const startEpoch = epoch;
  try {
    // Bare axios (not the intercepted `api` instance) so a failing refresh cannot recurse.
    const { data } = await axios.post<AuthResponse>('/auth/refresh', undefined, {
      baseURL: API_BASE_URL,
      withCredentials: true,
    });
    if (epoch !== startEpoch) return null; // logged out while the refresh was in flight
    setSession(data);
    return data.accessToken;
  } catch (err) {
    if (axios.isAxiosError(err) && (err.response?.status === 401 || err.response?.status === 403)) {
      clearSession();
    } else if (snapshot.status === 'unknown') {
      // Network/server error during bootstrap: stop "loading" and treat the visitor as anonymous.
      clearSession();
    }
    return null;
  }
}

async function withCrossTabLock(fn: () => Promise<string | null>): Promise<string | null> {
  const locks = typeof navigator !== 'undefined' ? navigator.locks : undefined;
  if (locks?.request) {
    // Serialize refreshes across tabs: the refresh cookie rotates, so two tabs racing with the
    // same cookie would make the second request look like token reuse.
    return await locks.request('chronic-refresh', fn);
  }
  return fn();
}

/**
 * Obtains a fresh access token via the httpOnly refresh cookie. Concurrent callers share one
 * in-flight request. Resolves to the new access token, or null when there is no valid session.
 */
export function refreshSession(): Promise<string | null> {
  if (typeof window === 'undefined') return Promise.resolve(null);
  if (!inflight) {
    inflight = withCrossTabLock(requestRefresh).finally(() => {
      inflight = null;
    });
  }
  return inflight;
}

/** Test helper: reset all module state. */
export function __resetSessionForTests(): void {
  accessToken = null;
  expiresAt = null;
  receivedAt = 0;
  epoch = 0;
  inflight = null;
  snapshot = UNKNOWN_SNAPSHOT;
  listeners.clear();
  expiredListeners.clear();
}
