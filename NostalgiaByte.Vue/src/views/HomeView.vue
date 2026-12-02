<script setup>
import ArcadeHeading from '../components/molecule/ArcadeHeading.vue'

const menuItems = [
  {
    code: '01',
    title: 'CONSOLE ARCHIVE',
    description: 'Browse the hardware leaderboard and search every console record.',
    to: { name: 'consoles' },
  },
  {
    code: '02',
    title: 'MANUFACTURER ARCHIVE',
    description: 'Explore the companies that built the machines in the archive.',
    to: { name: 'manufacturers' },
  },
  {
    code: '03',
    title: 'WORLD MAP',
    description: 'Explore manufacturer locations around the world.',
    to: { name: 'map' },
  },
]
</script>

<template>
  <div class="screen-frame home-screen">
    <section class="home-intro">
      <ArcadeHeading
        label="PLAYER 1 // MAIN MENU"
        title="MAIN MENU"
        tone="gold"
        description="SELECT AN ARCHIVE TO BEGIN"
      />
    </section>

    <nav class="home-menu" aria-label="Archive selection">
      <RouterLink
        v-for="(item, index) in menuItems"
        :key="item.code"
        :to="item.to"
        class="home-menu__item"
        :style="{ '--menu-delay': `${index * 90}ms` }"
      >
        <span class="home-menu__code">{{ item.code }}</span>
        <span class="home-menu__body">
          <strong>{{ item.title }}</strong>
          <span>{{ item.description }}</span>
        </span>
        <span class="home-menu__arrow" aria-hidden="true">&gt;</span>
      </RouterLink>
    </nav>

    <p class="home-status" aria-hidden="true">
      <span class="home-status__light" />
      {{ menuItems.length }} DESTINATIONS AVAILABLE
    </p>
  </div>
</template>

<style scoped>
.home-screen {
  min-height: 100%;
  display: flex;
  flex-direction: column;
  justify-content: center;
}

.home-intro {
  padding: 8px 0 28px;
}

.home-menu {
  display: grid;
  gap: 12px;
  width: min(680px, 100%);
  margin: 0 auto;
}

.home-menu__item {
  display: grid;
  grid-template-columns: 44px minmax(0, 1fr) 24px;
  align-items: center;
  gap: 16px;
  min-height: 90px;
  padding: 14px 18px;
  color: var(--neon-silver);
  text-decoration: none;
  background:
    linear-gradient(90deg, rgba(45, 255, 100, 0.08), transparent 55%),
    var(--crt-row);
  border: 2px solid rgba(45, 255, 100, 0.45);
  box-shadow: 5px 5px 0 rgba(7, 56, 20, 0.9);
  opacity: 0;
  transform: translateX(-10px);
  animation: menu-item-arrival 260ms steps(3) forwards;
  animation-delay: var(--menu-delay);
  transition: background-color 100ms steps(2), border-color 100ms steps(2), transform 100ms steps(2);
}

.home-menu__item:hover,
.home-menu__item:focus-visible {
  color: var(--crt-bg);
  background: var(--neon-gold);
  border-color: var(--neon-gold);
  box-shadow: 5px 5px 0 #8a4b00;
  transform: translate(3px, 3px);
}

.home-menu__code {
  align-self: stretch;
  display: grid;
  place-items: center;
  font-family: var(--pixel);
  font-size: 13px;
  color: var(--neon-gold);
  border-right: 1px solid var(--neon-green-dim);
}

.home-menu__item:hover .home-menu__code,
.home-menu__item:focus-visible .home-menu__code {
  color: var(--crt-bg);
  border-color: rgba(3, 8, 4, 0.3);
}

.home-menu__body {
  display: grid;
  gap: 8px;
  min-width: 0;
}

.home-menu__body strong {
  font-family: var(--pixel);
  font-size: 12px;
  font-weight: 400;
  line-height: 1.4;
}

.home-menu__body span {
  color: var(--muted);
  font-size: 13px;
  line-height: 1.45;
}

.home-menu__item:hover .home-menu__body span,
.home-menu__item:focus-visible .home-menu__body span {
  color: rgba(3, 8, 4, 0.78);
}

.home-menu__arrow {
  font-family: var(--pixel);
  font-size: 18px;
  color: var(--neon-cyan);
}

.home-menu__item:hover .home-menu__arrow,
.home-menu__item:focus-visible .home-menu__arrow {
  color: var(--crt-bg);
}

.home-status {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  margin: 26px 0 0;
  color: var(--muted);
  font-family: var(--pixel);
  font-size: 9px;
}

.home-status__light {
  width: 7px;
  height: 7px;
  background: var(--neon-green);
  box-shadow: 0 0 8px var(--neon-green);
}

@keyframes menu-item-arrival {
  to {
    opacity: 1;
    transform: translateX(0);
  }
}

@media (max-width: 520px) {
  .home-intro {
    padding-bottom: 20px;
  }

  .home-menu__item {
    grid-template-columns: 34px minmax(0, 1fr) 18px;
    gap: 12px;
    min-height: 100px;
    padding: 12px;
  }

  .home-menu__code {
    font-size: 10px;
  }

  .home-menu__body strong {
    font-size: 10px;
  }

  .home-menu__body span {
    font-size: 12px;
  }
}
</style>
