<script setup>
import PixelButton from '../atom/PixelButton.vue'
import { useSortableTable } from '../composables/useSortableTable'

const props = defineProps({
  consoles: {
    type: Array,
    required: true,
  },
  manufacturers: {
    type: Array,
    default: () => [],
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

function openEditor(gameConsole) {
  if (props.canEdit && !props.busy) {
    emit('edit', gameConsole)
  }
}

function handleRowKeydown(event, gameConsole) {
  if (event.key === 'Enter' || event.key === ' ') {
    event.preventDefault()
    openEditor(gameConsole)
  }
}

function manufacturerName(manufacturers, id) {
  return manufacturers.find((manufacturer) => manufacturer.id === Number(id))?.name
    ?? `MAKER #${id}`
}

function releaseYear(value) {
  const date = new Date(value)
  return Number.isNaN(date.getTime()) ? '----' : date.getUTCFullYear()
}

function formatUnits(value) {
  return new Intl.NumberFormat('en-GB').format(value)
}

const {
  sortedItems: sortedConsoles,
  toggleSort,
  ariaSort,
  sortIndicator,
} = useSortableTable(
  () => props.consoles,
  {
    name: (gameConsole) => gameConsole.name,
    manufacturer: (gameConsole) => manufacturerName(props.manufacturers, gameConsole.manufacturerID),
    releaseYear: (gameConsole) => gameConsole.releaseDate ? new Date(gameConsole.releaseDate).getTime() : null,
    consoleGeneration: (gameConsole) => gameConsole.consoleGeneration,
    unitsSold: (gameConsole) => Number(gameConsole.unitsSold) || 0,
    status: (gameConsole) => gameConsole.isDiscontinued ? 'offline' : 'active',
  },
  { key: 'unitsSold', direction: 'desc' },
)
</script>

<template>
  <div class="management-table-scroll" role="region" aria-label="Game console records" tabindex="0">
    <table class="management-table">
      <thead>
        <tr>
          <th scope="col" :aria-sort="ariaSort('name')">
            <button class="table-sort-button" type="button" aria-label="Sort by console name" @click="toggleSort('name')">
              CONSOLE <span aria-hidden="true">{{ sortIndicator('name') }}</span>
            </button>
          </th>
          <th scope="col" :aria-sort="ariaSort('manufacturer')">
            <button class="table-sort-button" type="button" aria-label="Sort by manufacturer" @click="toggleSort('manufacturer')">
              MAKER <span aria-hidden="true">{{ sortIndicator('manufacturer') }}</span>
            </button>
          </th>
          <th scope="col" :aria-sort="ariaSort('releaseYear')">
            <button class="table-sort-button" type="button" aria-label="Sort by release year" @click="toggleSort('releaseYear')">
              YEAR <span aria-hidden="true">{{ sortIndicator('releaseYear') }}</span>
            </button>
          </th>
          <th scope="col" :aria-sort="ariaSort('consoleGeneration')">
            <button class="table-sort-button" type="button" aria-label="Sort by console generation" @click="toggleSort('consoleGeneration')">
              GEN <span aria-hidden="true">{{ sortIndicator('consoleGeneration') }}</span>
            </button>
          </th>
          <th scope="col" :aria-sort="ariaSort('unitsSold')">
            <button class="table-sort-button" type="button" aria-label="Sort by units sold" @click="toggleSort('unitsSold')">
              UNITS <span aria-hidden="true">{{ sortIndicator('unitsSold') }}</span>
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
          v-for="gameConsole in sortedConsoles"
          :key="gameConsole.id"
          :class="{ 'management-table__row--interactive': canEdit }"
          :tabindex="canEdit ? 0 : undefined"
          @click="openEditor(gameConsole)"
          @keydown.enter="handleRowKeydown($event, gameConsole)"
          @keydown.space="handleRowKeydown($event, gameConsole)"
        >
          <th scope="row">{{ gameConsole.name }}</th>
          <td>{{ manufacturerName(manufacturers, gameConsole.manufacturerID) }}</td>
          <td>{{ releaseYear(gameConsole.releaseDate) }}</td>
          <td>{{ gameConsole.consoleGeneration }}</td>
          <td>{{ formatUnits(gameConsole.unitsSold) }}</td>
          <td>
            <span :class="gameConsole.isDiscontinued ? 'status-chip status-chip--muted' : 'status-chip'">
              {{ gameConsole.isDiscontinued ? 'OFFLINE' : 'ACTIVE' }}
            </span>
          </td>
          <td v-if="canEdit" class="management-table__actions">
            <PixelButton
              v-if="canDelete"
              variant="secondary"
              class="pixel-btn--danger"
              :disabled="busy"
              @click.stop="emit('delete', gameConsole)"
            >
              DELETE
            </PixelButton>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>