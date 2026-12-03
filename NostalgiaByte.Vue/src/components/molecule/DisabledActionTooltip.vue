<script setup>
defineProps({
  id: { type: String, required: true },
  message: { type: String, required: true },
})

function positionTooltip(event) {
  const trigger = event.currentTarget
  const tooltip = trigger.querySelector('.disabled-action-tooltip__text')
  const triggerRect = trigger.getBoundingClientRect()
  const containingBlockRect = trigger.closest('.screen-frame')?.getBoundingClientRect()
  const tooltipWidth = Math.min(280, window.innerWidth - 48)
  const tooltipHeight = tooltip?.getBoundingClientRect().height ?? 72
  const top = triggerRect.bottom + 10 + tooltipHeight <= window.innerHeight
    ? triggerRect.bottom + 10
    : triggerRect.top - tooltipHeight - 10
  const left = Math.min(Math.max(24, triggerRect.right - tooltipWidth), window.innerWidth - tooltipWidth - 24)
  trigger.style.setProperty('--tooltip-left', `${left - (containingBlockRect?.left ?? 0)}px`)
  trigger.style.setProperty('--tooltip-top', `${Math.max(24, top) - (containingBlockRect?.top ?? 0)}px`)
}

function dismissTooltip(event) {
  event.currentTarget.blur()
}
</script>

<template>
  <span
    class="disabled-action-tooltip"
    tabindex="0"
    :aria-describedby="id"
    @click.stop="dismissTooltip"
    @keydown.stop
    @mouseenter="positionTooltip"
    @focusin="positionTooltip"
    @mouseleave="dismissTooltip"
  >
    <slot />
    <span :id="id" class="disabled-action-tooltip__text" role="tooltip">{{ message }}</span>
  </span>
</template>