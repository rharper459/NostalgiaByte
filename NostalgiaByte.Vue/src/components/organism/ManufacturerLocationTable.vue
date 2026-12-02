<script setup>
import PixelButton from '../atom/PixelButton.vue'
import { useSortableTable } from '../composables/useSortableTable'

const props = defineProps({
  locations: { type: Array, required: true },
  manufacturerName: { type: Function, required: true },
  canEdit: Boolean,
  busy: Boolean,
})

const emit = defineEmits(['edit', 'delete'])

const {
  sortedItems: sortedLocations,
  toggleSort,
  ariaSort,
  sortIndicator,
} = useSortableTable(
  () => props.locations,
  {
    manufacturer: (location) => props.manufacturerName(location.manufacturerID),
    name: (location) => location.name,
    latitude: (location) => Number(location.latitude),
    longitude: (location) => Number(location.longitude),
    primary: (location) => location.isPrimary,
  },
  { key: 'manufacturer', direction: 'asc' },
)
</script>

<template>
  <div class="management-table-scroll" role="region" aria-label="Manufacturer locations" tabindex="0">
    <table class="management-table">
      <thead>
        <tr>
          <th scope="col" :aria-sort="ariaSort('manufacturer')">
            <button class="table-sort-button" type="button" aria-label="Sort by manufacturer" @click="toggleSort('manufacturer')">
              MANUFACTURER <span aria-hidden="true">{{ sortIndicator('manufacturer') }}</span>
            </button>
          </th>
          <th scope="col" :aria-sort="ariaSort('name')">
            <button class="table-sort-button" type="button" aria-label="Sort by location" @click="toggleSort('name')">
              LOCATION <span aria-hidden="true">{{ sortIndicator('name') }}</span>
            </button>
          </th>
          <th scope="col" :aria-sort="ariaSort('latitude')">
            <button class="table-sort-button" type="button" aria-label="Sort by latitude" @click="toggleSort('latitude')">
              LATITUDE <span aria-hidden="true">{{ sortIndicator('latitude') }}</span>
            </button>
          </th>
          <th scope="col" :aria-sort="ariaSort('longitude')">
            <button class="table-sort-button" type="button" aria-label="Sort by longitude" @click="toggleSort('longitude')">
              LONGITUDE <span aria-hidden="true">{{ sortIndicator('longitude') }}</span>
            </button>
          </th>
          <th scope="col" :aria-sort="ariaSort('primary')">
            <button class="table-sort-button" type="button" aria-label="Sort by primary location" @click="toggleSort('primary')">
              PRIMARY <span aria-hidden="true">{{ sortIndicator('primary') }}</span>
            </button>
          </th>
          <th v-if="canEdit" scope="col"><span class="sr-only">Actions</span></th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="location in sortedLocations" :key="location.id">
          <th scope="row">{{ manufacturerName(location.manufacturerID) }}</th>
          <td>{{ location.name }}</td>
          <td>{{ location.latitude }}</td>
          <td>{{ location.longitude }}</td>
          <td>{{ location.isPrimary ? 'YES' : 'NO' }}</td>
          <td v-if="canEdit" class="management-table__actions">
            <PixelButton variant="secondary" :disabled="busy" @click="emit('edit', location)">EDIT</PixelButton>
            <PixelButton variant="secondary" class="pixel-btn--danger" :disabled="busy" @click="emit('delete', location)">DELETE</PixelButton>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>