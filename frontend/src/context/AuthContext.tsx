"use client";

import React, { createContext, useCallback, useContext, useEffect, useMemo, useSyncExternalStore } from 'react';
import { useRouter } from 'next/navigation';
import api from '@/lib/api';
import {
  type AuthResponse,
  type SessionUser,
  clearSession,
  getServerSessionSnapshot,
  getSessionSnapshot,
  onSessionExpired,
  refreshSession,
  removeLegacyTokens,
  setSession,
  subscribe,
  updateSessionUser,
} from '@/lib/session';

type User = SessionUser;

interface AuthContextType {
  user: User | null;
  loading: boolean;
  login: (auth: AuthResponse) => void;
  logout: () => Promise<void>;
  /** Replaces the cached user (profile edits). */
  updateUser: (user: User) => void;
  /** Ends the session locally without calling the API (account already deleted), then shows the login page. */
  endSession: () => void;
}

const AuthContext = createContext<AuthContextType>({
  user: null,
  loading: true,
  login: () => {},
  logout: async () => {},
  updateUser: () => {},
  endSession: () => {},
});

const AUTH_CHANNEL = 'chronic-auth';
type AuthMessage = { type: 'logout' };

function openAuthChannel(): BroadcastChannel | null {
  return typeof BroadcastChannel !== 'undefined' ? new BroadcastChannel(AUTH_CHANNEL) : null;
}

/** Clears the in-memory session and tells other tabs to do the same. */
function endLocalSession() {
  clearSession();
  const channel = openAuthChannel();
  if (channel) {
    channel.postMessage({ type: 'logout' } satisfies AuthMessage);
    channel.close();
  }
}

export const AuthProvider = ({ children }: { children: React.ReactNode }) => {
  const router = useRouter();
  // The server render and hydration both see the "unknown" snapshot, so they always match.
  const session = useSyncExternalStore(subscribe, getSessionSnapshot, getServerSessionSnapshot);
  const user = session.user;
  const loading = session.status === 'unknown';

  // Bootstrap: obtain an access token from the httpOnly refresh cookie (client only).
  useEffect(() => {
    removeLegacyTokens();
    if (getSessionSnapshot().status === 'unknown') {
      void refreshSession();
    }
  }, []);

  // An API call could not renew the session: send the user to the login page.
  useEffect(() => onSessionExpired(() => router.push('/login')), [router]);

  // Cross-tab logout: other tabs drop their in-memory session too.
  useEffect(() => {
    const channel = openAuthChannel();
    if (!channel) return;
    channel.onmessage = (event: MessageEvent<AuthMessage>) => {
      if (event.data?.type !== 'logout') return;
      const wasLoggedIn = getSessionSnapshot().status === 'authenticated';
      clearSession();
      if (wasLoggedIn) router.push('/login');
    };
    return () => channel.close();
  }, [router]);

  const login = useCallback((auth: AuthResponse) => {
    setSession(auth);
    router.push('/dashboard');
  }, [router]);

  const logout = useCallback(async () => {
    try {
      await api.post('/auth/logout');
    } catch {
      // Revocation failed (network, already expired) — still end the session locally.
    }
    endLocalSession();
    router.push('/login');
  }, [router]);

  const endSession = useCallback(() => {
    endLocalSession();
    router.push('/login');
  }, [router]);

  const updateUser = useCallback((next: User) => updateSessionUser(next), []);

  const value = useMemo(
    () => ({ user, loading, login, logout, updateUser, endSession }),
    [user, loading, login, logout, updateUser, endSession],
  );

  return (
    <AuthContext.Provider value={value}>
      {children}
    </AuthContext.Provider>
  );
};

export const useAuth = () => useContext(AuthContext);
