<script setup lang="ts">
  interface Props {
    align?: 'start' | 'center' | 'end' | 'between'
    separator?: string
  }

  withDefaults(defineProps<Props>(), {
    align: 'between',
    separator: '',
  })
</script>

<template>
  <footer
    class="app-footer"
    :class="[`app-footer--align-${align}`, { 'app-footer--with-separator': Boolean(separator) }]"
    :style="separator ? { '--footer-sep': `'${separator}'` } : undefined"
  >
    <slot />
  </footer>
</template>

<style lang="scss" scoped>
.app-footer {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 0.4rem 1.25rem;
  font-size: $fs-12;
  color: $cl-8;

  &--align-start {
    justify-content: flex-start;
  }

  &--align-center {
    justify-content: center;
  }

  &--align-end {
    justify-content: flex-end;
  }

  &--align-between {
    justify-content: space-between;
  }

  :slotted(span) {
    min-width: 0;
  }

  &--with-separator :slotted(span:not(:last-child))::after {
    content: var(--footer-sep);
    margin-left: 1.25rem;
    opacity: 0.5;
  }
}
</style>