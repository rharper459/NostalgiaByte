<script setup>
import { useSortableTable } from '../composables/useSortableTable'
import RankBadge from '../atom/RankBadge.vue'

const props = defineProps({
  consoles: {
    type: Array,
    required: true,
  },
})

function rowTier(index) {
  if (index === 0) return 'is-rank-1'
  if (index === 1) return 'is-rank-2'
  if (index === 2) return 'is-rank-3'
  return 'is-rank-other'
}

function formatUnits(value) {
  return new Intl.NumberFormat('en-GB').format(value ?? 0)
}

const {
  sortedItems: sortedConsoles,
  toggleSort,
  ariaSort,
  sortIndicator,
} = useSortableTable(
  () => props.consoles,
  {
    name: (console) => console.name,
    manufacturer: (console) => console.manufacturer,
    releaseYear: (console) => console.releaseYear === '----' ? null : Number(console.releaseYear),
    unitsSold: (console) => Number(console.unitsSold) || 0,
    description: (console) => console.description,
  },
  { key: 'unitsSold', direction: 'desc' },
)
</script>

<template>
  <div class="leaderboard-scroll" role="region" aria-label="Console catalog table" tabindex="0">
    <table class="leaderboard">
      <thead>
        <tr>
          <th scope="col" aria-sort="none">RNK</th>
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
          <th scope="col" :aria-sort="ariaSort('unitsSold')">
            <button class="table-sort-button" type="button" aria-label="Sort by units sold" @click="toggleSort('unitsSold')">
              UNITS SOLD <span aria-hidden="true">{{ sortIndicator('unitsSold') }}</span>
            </button>
          </th>
          <th scope="col" :aria-sort="ariaSort('description')">
            <button class="table-sort-button" type="button" aria-label="Sort by notes" @click="toggleSort('description')">
              NOTES <span aria-hidden="true">{{ sortIndicator('description') }}</span>
            </button>
          </th>
        </tr>
      </thead>
      <tbody>
        <tr
          v-for="(console, index) in sortedConsoles"
          :key="console.id"
          :class="rowTier(index)"
        >
          <td class="leaderboard-rank">
            <RankBadge :rank="index + 1" />
          </td>
          <th scope="row">{{ console.name }}</th>
          <td class="leaderboard-maker">{{ console.manufacturer }}</td>
          <td class="leaderboard-year">{{ console.releaseYear }}</td>
          <td class="leaderboard-units">{{ formatUnits(console.unitsSold) }}</td>
          <td class="leaderboard-notes">{{ console.description || '---' }}</td>
        </tr>
      </tbody>
    </table>
  </div>
</template>