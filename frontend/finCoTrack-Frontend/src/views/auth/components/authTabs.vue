<script setup lang="ts">
  export type AuthMode = 'login' | 'register'

  interface Props {
    modelValue: AuthMode
  }

  defineProps<Props>()

  const emit = defineEmits<{
    'update:modelValue': [value: AuthMode]
  }>()

  const selectTab = (mode: AuthMode) => {
    emit('update:modelValue', mode)
  }
</script>

<template>
  <div class="segmented-tabs" role="tablist" aria-label="Modo de autenticación">
    <button
      type="button"
      role="tab"
      class="segmented-tabs-btn"
      :class="{ 'is-active': modelValue === 'login' }"
      :aria-selected="modelValue === 'login'"
      @click="selectTab('login')"
    >
      Iniciar sesión
    </button>

    <button
      type="button"
      role="tab"
      class="segmented-tabs-btn"
      :class="{ 'is-active': modelValue === 'register' }"
      :aria-selected="modelValue === 'register'"
      @click="selectTab('register')"
    >
      Registrarse
    </button>
  </div>
</template>

<style lang="scss" scoped>
.segmented-tabs {
  display: flex;
  align-items: center;
  width: 100%;
  padding: $pd-9;
  border-radius: 14px;
  background: rgba($cl-2, 0.05);
  border: 1px solid rgba($cl-1, 0.12);

  &-btn {
    flex: 1 1 0%;
    min-width: 0;
    padding: 0.65rem $pd-1;
    border: 1px solid transparent;
    border-radius: 10px;
    background: transparent;
    color: $cl-2;
    font-family: inherit;
    font-size: clamp(0.9rem, 1.1vw, 1rem);
    font-weight: 500;
    line-height: 1.2;
    cursor: pointer;
    transition:
      background-color 0.2s ease,
      color 0.2s ease,
      box-shadow 0.2s ease,
      border-color 0.2s ease;

    &:hover:not(.is-active) {
      background: rgba($cl-1, 0.04);
    }

    &:focus-visible {
      outline: 2px solid $cl-1;
      outline-offset: 2px;
    }

    &.is-active {
      flex: 1.5 1 0%;
      background: $cl-7;
      color: $cl-1; // texto oscuro legible sobre fondo claro
      font-weight: 600;
      border-color: rgba($cl-1, 0.08);
      box-shadow: 0 2px 6px rgba(0, 0, 0, 0.06);
    }
  }
}
</style>
