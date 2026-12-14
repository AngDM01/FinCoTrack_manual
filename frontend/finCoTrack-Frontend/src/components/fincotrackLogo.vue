<script setup lang="ts">
  const logoApp = 'F'
</script>

<template>
  <div class="square-badge">
    <span>{{ logoApp }}</span>
  </div>
</template>


<style lang="scss" scoped>
  .square-badge {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 3rem;
  height: 3rem;
  background: $cl-9;
  border-radius: 12px;
  border: 2px solid $cl-10;

  span {
    line-height: 1;
    color: $cl-7;
    font-size: 1.5rem;
    font-weight: bold;

    transform: translateY(0.05rem);
  }
}
</style>