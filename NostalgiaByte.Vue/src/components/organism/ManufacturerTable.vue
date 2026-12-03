<script setup>
import PixelButton from '../atom/PixelButton.vue'
import { useSortableTable } from '../composables/useSortableTable'

const props = defineProps({
  manufacturers: {
    type: Array,
    required: true,
  },
  busy: {
    type: Boolean,
    default: false,
  },
  canEdit: {
    type: Boolean,
    default: false,
  },
  canDelete: {
    type: Boolean,
    default: false,
  },
})

const emit = defineEmits(['edit', 'delete'])

function openEditor(manufacturer) {
  if (props.canEdit && !props.busy) {
    emit('edit', manufacturer)
  }
}

function handleRowKeydown(event, manufacturer) {
  if (event.key === 'Enter' || event.key === ' ') {
    event.preventDefault()
    openEditor(manufacturer)
  }
}

function foundedYear(value) {
  const date = new Date(value)
  return Number.isNaN(date.getTime()) ? '----' : date.getUTCFullYear()
}

function formatConsoleCount(value) {
  return new Intl.NumberFormat('en-GB').format(value ?? 0)
}

const deleteBlockedMessage = 'DELETE DISABLED. REMOVE OR REASSIGN THIS MANUFACTURER\'S CONSOLES FIRST.'

function hasActiveConsoles(manufacturer) {
  return Number(manufacturer.totalConsolesCount) > 0
}

function deleteTooltipId(manufacturer) {
  return `manufacturer-delete-help-${manufacturer.id}`
}

function positionDeleteTooltip(event) {
  const trigger = event.currentTarget
  const tooltip = trigger.querySelector('.manufacturer-delete-tooltip__text')
  const triggerRect = trigger.getBoundingClientRect()
  const containingBlock = trigger.closest('.screen-frame')
  const containingBlockRect = containingBlock?.getBoundingClientRect()
  const tooltipWidth = Math.min(280, window.innerWidth - 48)
  const tooltipHeight = tooltip?.getBoundingClientRect().height ?? 72
  const top = triggerRect.bottom + 10 + tooltipHeight <= window.innerHeight
    ? triggerRect.bottom + 10
    : triggerRect.top - tooltipHeight - 10
  const left = Math.min(
    Math.max(24, triggerRect.right - tooltipWidth),
    window.innerWidth - tooltipWidth - 24,
  )

  trigger.style.setProperty(
    '--manufacturer-tooltip-left',
    `${left - (containingBlockRect?.left ?? 0)}px`,
  )
  trigger.style.setProperty(
    '--manufacturer-tooltip-top',
    `${Math.max(24, top) - (containingBlockRect?.top ?? 0)}px`,
  )
}

function dismissDeleteTooltip(event) {
  event.currentTarget.blur()
}

const {
  sortedItems: sortedManufacturers,
  toggleSort,
  ariaSort,
  sortIndicator,
} = useSortableTable(
  () => props.manufacturers,
  {
    name: (manufacturer) => manufacturer.name,
    country: (manufacturer) => manufacturer.countryofOrigin,
    foundedDate: (manufacturer) => manufacturer.foundedDate ? new Date(manufacturer.foundedDate).getTime() : null,
    consoleCount: (manufacturer) => Number(manufacturer.totalConsolesCount) || 0,
    status: (manufacturer) => manufacturer.isActive ? 'active' : 'inactive',
  },
  { key: 'name', direction: 'asc' },
)
</script>

<template>
  <div class="management-table-scroll" role="region" aria-label="Manufacturer records" tabindex="0">
    <table class="management-table">
      <thead>
        <tr>
          <th scope="col" :aria-sort="ariaSort('name')">
            <button class="table-sort-button" type="button" aria-label="Sort by manufacturer name" @click="toggleSort('name')">
              MANUFACTURER <span aria-hidden="true">{{ sortIndicator('name') }}</span>
            </button>
          </th>
          <th scope="col" :aria-sort="ariaSort('country')">
            <button class="table-sort-button" type="button" aria-label="Sort by country of origin" @click="toggleSort('country')">
              ORIGIN <span aria-hidden="true">{{ sortIndicator('country') }}</span>
            </button>
          </th>
          <th scope="col" :aria-sort="ariaSort('foundedDate')">
            <button class="table-sort-button" type="button" aria-label="Sort by founded year" @click="toggleSort('foundedDate')">
              FOUNDED <span aria-hidden="true">{{ sortIndicator('foundedDate') }}</span>
            </button>
          </th>
          <th scope="col" :aria-sort="ariaSort('consoleCount')">
            <button class="table-sort-button" type="button" aria-label="Sort by console count" @click="toggleSort('consoleCount')">
              CONSOLES <span aria-hidden="true">{{ sortIndicator('consoleCount') }}</span>
            </button>
          </th>
          <th scope="col" :aria-sort="ariaSort('status')">
            <button class="table-sort-button" type="button" aria-label="Sort by status" @click="toggleSort('status')">
              STATUS <span aria-hidden="true">{{ sortIndicator('status') }}</span>
            </button>
          </th>
          <th v-if="canEdit" scope="col"><span class="sr-only">Actions</span></th>
        </tr>
      </thead>
      <tbody>
        <tr
          v-for="manufacturer in sortedManufacturers"
          :key="manufacturer.id"
          :class="{ 'management-table__row--interactive': canEdit }"
          :tabindex="canEdit ? 0 : undefined"
          @click="openEditor(manufacturer)"
          @keydown.enter="handleRowKeydown($event, manufacturer)"
          @keydown.space="handleRowKeydown($event, manufacturer)"
        >
          <th scope="row">{{ manufacturer.name }}</th>
          <td>{{ manufacturer.countryofOrigin }}</td>
          <td>{{ foundedYear(manufacturer.foundedDate) }}</td>
          <td>{{ formatConsoleCount(manufacturer.totalConsolesCount) }}</td>
          <td>
            <span :class="manufacturer.isActive ? 'status-chip' : 'status-chip status-chip--muted'">
              {{ manufacturer.isActive ? 'ACTIVE' : 'INACTIVE' }}
            </span>
          </td>
          <td v-if="canEdit" class="management-table__actions">
            <PixelButton
              variant="secondary"
              :disabled="busy"
              @click.stop="emit('edit', manufacturer)"
            >
              EDIT
            </PixelButton>
            <span
              v-if="canDelete && hasActiveConsoles(manufacturer)"
              class="manufacturer-delete-tooltip manufacturer-delete-tooltip--blocked"
              tabindex="0"
              :aria-describedby="deleteTooltipId(manufacturer)"
              @click.stop="dismissDeleteTooltip"
              @keydown.stop
              @mouseenter="positionDeleteTooltip"
              @focusin="positionDeleteTooltip"
              @mouseleave="dismissDeleteTooltip"
            >
              <PixelButton
                variant="secondary"
                class="pixel-btn--danger"
                :disabled="true"
              >
                DELETE
              </PixelButton>
              <span
                :id="deleteTooltipId(manufacturer)"
                class="manufacturer-delete-tooltip__text"
                role="tooltip"
              >
                {{ deleteBlockedMessage }}
              </span>
            </span>
            <PixelButton
              v-else-if="canDelete"
              variant="secondary"
              class="pixel-btn--danger"
              :disabled="busy"
              @click.stop="emit('delete', manufacturer)"
            >
              DELETE
            </PixelButton>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>
