<script setup lang="ts">
  import { computed } from 'vue'

  interface Props {
    color?: string
    size?: string
    borderWidth?: string
  }

  const props = withDefaults(defineProps<Props>(), {
    color: 'rgba(255, 255, 255, 0.12)',
    size: 'clamp(180px, 28vw, 420px)',
    borderWidth: '1px',
  })

  const ringStyle = computed(() => ({
    width: props.size,
    height: props.size,
    borderColor: props.color,
    borderWidth: props.borderWidth,
  }))
</script>

<template>
  <div class="circle-ring" :style="ringStyle" aria-hidden="true"></div>
</template>

<style lang="scss" scoped>
  .circle-ring {
    position: absolute;
    border-radius: 50%;
    border-style: solid;
    background: transparent;
    pointer-events: none;
    z-index: 0;
  }
</style>