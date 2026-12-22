<script setup lang="ts">
  import { useAlertStore } from '../stores/alert'

  const alerts = useAlertStore()
</script>

<template>
  <Teleport to="body">
    <Transition name="global-alert">
      <div
        v-if="alerts.alert"
        class="global-alert"
        :class="`global-alert--${alerts.alert.tone}`"
        :role="alerts.alert.tone === 'error' || alerts.alert.tone === 'warning' ? 'alert' : 'status'"
      >
        <p>{{ alerts.alert.message }}</p>
        <button type="button" aria-label="Cerrar notificación" @click="alerts.dismissAlert">
          ×
        </button>
      </div>
    </Transition>
  </Teleport>
</template>

<style lang="scss" scoped>
  .global-alert {
    position: fixed;
    z-index: 1000;
    top: 1rem;
    right: 1rem;
    display: flex;
    align-items: flex-start;
    gap: 0.75rem;
    width: min(28rem, calc(100vw - 2rem));
    padding: 1rem;
    border: 1px solid;
    border-left-width: 4px;
    border-radius: 0.5rem;
    box-shadow: 0 12px 30px rgba(0, 0, 0, 0.18);
    font-size: $fs-9;
    line-height: 1.45;

    p { margin: 0; }

    button {
      flex: 0 0 auto;
      margin: -0.25rem -0.25rem 0 auto;
      padding: 0.2rem 0.35rem;
      border: 0;
      background: transparent;
      color: inherit;
      font: inherit;
      font-size: 1.2rem;
      line-height: 1;
      cursor: pointer;

      &:focus-visible {
        outline: 2px solid currentColor;
        outline-offset: 2px;
      }
    }

    &--info {
      border-color: #b2ddff;
      border-left-color: #175cd3;
      background: #eff8ff;
      color: #1849a9;
    }

    &--success {
      border-color: #abefc6;
      border-left-color: #067647;
      background: #ecfdf3;
      color: #05603a;
    }

    &--warning {
      border-color: #fedf89;
      border-left-color: #b54708;
      background: #fffaeb;
      color: #93370d;
    }

    &--error {
      border-color: #fecdca;
      border-left-color: #b42318;
      background: #fef3f2;
      color: #912018;
    }
  }

  .global-alert-enter-active,
  .global-alert-leave-active {
    transition: opacity 0.18s ease, transform 0.18s ease;
  }

  .global-alert-enter-from,
  .global-alert-leave-to {
    transform: translateY(-0.5rem);
    opacity: 0;
  }
</style>
