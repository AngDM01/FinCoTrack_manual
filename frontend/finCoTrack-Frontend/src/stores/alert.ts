import { defineStore } from 'pinia'
import { ref } from 'vue'

export type AlertTone = 'info' | 'success' | 'warning' | 'error'

export interface GlobalAlert {
  message: string
  tone: AlertTone
}

export const useAlertStore = defineStore('alert', () => {
  const alert = ref<GlobalAlert | null>(null)
  let dismissTimer: ReturnType<typeof setTimeout> | undefined

  const dismissAlert = (): void => {
    if (dismissTimer !== undefined) {
      clearTimeout(dismissTimer)
      dismissTimer = undefined
    }

    alert.value = null
  }

  const showAlert = (
    message: string,
    tone: AlertTone = 'info',
    durationMs = 5000,
  ): void => {
    dismissAlert()
    alert.value = { message, tone }

    if (durationMs > 0) {
      dismissTimer = setTimeout(dismissAlert, durationMs)
    }
  }

  return { alert, dismissAlert, showAlert }
})
