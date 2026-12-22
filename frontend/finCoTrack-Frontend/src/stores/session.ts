import { defineStore } from 'pinia'

export type SessionStatus = 'unknown' | 'authenticated' | 'anonymous'

export const useSessionStore = defineStore('session', {
  state: () => ({
    status: 'unknown' as SessionStatus,
  }),
  actions: {
    markAuthenticated(): void {
      this.status = 'authenticated'
    },
    clearSession(): void {
      this.status = 'anonymous'
    },
  },
})
