<script setup lang="ts">
  import fincotrackLogo from './fincotrackLogo.vue'
  import circleRing from './circleRing.vue'

  const appTitle = 'FinCoTrack'
</script>

<template>
  <aside class="banner">
    <div class="brand-logo">
      <fincotrackLogo />
      <span>{{ appTitle }}</span>
    </div>

    <circleRing
      class="ring-top-left"
      color="rgba(255, 255, 255, 0.12)"
      size="clamp(300px, 40vw, 800px)"
    />

    <div class="mainly">
      <div class="eyebrow">FINANZAS PERSONALES</div>
      <h1 class="hero-title">
        Dale un rumbo <br />
        a <span class="highlight-2">tu dinero.</span>
      </h1>
      <p class="hero-subtitle">
        Entiende tus gastos, arma un presupuesto y avanza hacia tus metas de ahorro.
      </p>
    </div>

    <div class="footer-note">
      <span>Pequeños pasos, mejores decisiones.</span>
    </div>

    <circleRing
      class="ring-bottom-right-2"
      color="rgba(255, 255, 255, 0.10)"
      size="clamp(300px, 52vw, 800px)"
    />

    <circleRing
      class="ring-bottom-right"
      color="rgba(255, 255, 255, 0.10)"
      size="clamp(150px, 26vw, 400px)"
    />
  </aside>
</template>

<style lang="scss" scoped>
  .banner {
    width: 100%;
    height: 100%;
    min-height: 100%;
    display: flex;
    flex-direction: column;
    justify-content: space-between;
    background: $cl-1;
    padding: $pd-6;
    position: relative;
    overflow: hidden;

    .mainly {
      flex: 1;
      display: flex;
      flex-direction: column;
      justify-content: center;
      gap: $gp-6;
      padding-block: $pd-7;
    }
  }

  .brand-logo {
    display: flex;
    align-items: center;
    gap: $gp-1;
    color: $cl-7;
    font-size: $fs-8;
    font-weight: $fw-2;
  }

  .eyebrow {
    font-size: $fs-9;
    font-weight: $fw-1;
    letter-spacing: 0.16em;
    text-transform: uppercase;
    color: $cl-5;
  }

  .hero-title {
    font-size: $fs-10;
    font-weight: $fw-2;
    line-height: 1.04;
    letter-spacing: -0.025em;
    color: $cl-7;
    max-width: 18ch;
  }

  .hero-subtitle {
    font-size: $fs-11;
    line-height: 1.5;
    color: $cl-11;
    max-width: 44ch;
  }

  .footer-note {
    font-size: $fs-12;
    color: $cl-5;
  }

  .highlight-2 {
    color: $cl-4;
  }

  .brand-logo,
  .mainly,
  .footer-note {
    position: relative;
    z-index: 1;
  }

  .ring-top-left {
    top: 0;
    left: 0;
    transform: translate(-28%, -55%);
  }

  .ring-bottom-right-2 {
    bottom: 0;
    right: 0;
    transform: translate(37%, -35%);
  }

  .ring-bottom-right {
    bottom: 0;
    right: 0;
    transform: translate(20%, -120%);
  }
</style>
