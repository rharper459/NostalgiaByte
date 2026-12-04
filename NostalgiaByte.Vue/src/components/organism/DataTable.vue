<script setup>
import { useSortableTable } from '../composables/useSortableTable'
import RankBadge from '../atom/RankBadge.vue'

const props = defineProps({
  items: { type: Array, required: true },
  columns: { type: Array, required: true },
  defaultSort: { type: Object, required: true },
  label: { type: String, required: true },
  interactive: Boolean,
  busy: Boolean,
  showActions: Boolean,
  variant: { type: String, default: 'management' },
  rowKey: { type: Function, default: (item) => item.id },
  rowClass: { type: Function, default: () => '' },
})

const emit = defineEmits(['select'])

const { sortedItems, toggleSort, ariaSort, sortIndicator } = useSortableTable(
  () => props.items,
  () => Object.fromEntries(props.columns.filter((column) => column.sortable !== false).map((column) => [column.key, column.sortValue ?? column.value])),
  props.defaultSort,
)

function selectRow(item, event) {
  if (event?.target?.closest('button, a, input, select, textarea, [data-row-click-ignore]')) return
  if (props.interactive && !props.busy) emit('select', item)
}

function handleRowKeydown(event, item) {
  if (event.target !== event.currentTarget) return
  if (event.key === 'Enter' || event.key === ' ') {
    event.preventDefault()
    selectRow(item)
  }
}
</script>

<template>
  <div :class="variant === 'leaderboard' ? 'leaderboard-scroll' : 'management-table-scroll'" role="region" :aria-label="label" tabindex="0">
    <table :class="variant === 'leaderboard' ? 'leaderboard' : 'management-table'">
      <thead>
        <tr>
          <th v-if="variant !== 'leaderboard'" class="management-table__rank-heading" scope="col">RANK</th>
          <th v-for="column in columns" :key="column.key" scope="col" :aria-sort="ariaSort(column.key)">
            <button v-if="column.sortable !== false" class="table-sort-button" type="button" :aria-label="column.sortLabel" @click="toggleSort(column.key)">
              {{ column.label }} <span aria-hidden="true">{{ sortIndicator(column.key) }}</span>
            </button>
            <span v-else>{{ column.label }}</span>
          </th>
          <th v-if="showActions" scope="col"><span class="sr-only">Actions</span></th>
        </tr>
      </thead>
      <tbody>
        <tr
          v-for="(item, rowIndex) in sortedItems"
          :key="rowKey(item)"
          :class="[rowClass(item, rowIndex), { 'management-table__row--interactive': interactive }]"
          :tabindex="interactive ? 0 : undefined"
          @click="selectRow(item, $event)"
          @keydown="handleRowKeydown($event, item)"
        >
          <td v-if="variant !== 'leaderboard'" class="management-table__rank">
            <RankBadge :rank="rowIndex + 1" />
          </td>
          <component
            :is="(column.rowHeader ?? index === 0) ? 'th' : 'td'"
            v-for="(column, index) in columns"
            :key="column.key"
            :scope="(column.rowHeader ?? index === 0) ? 'row' : undefined"
            :class="column.cellClass"
          >
            <slot :name="`cell-${column.key}`" :item="item" :index="rowIndex">{{ column.value?.(item) }}</slot>
          </component>
          <td v-if="showActions" class="management-table__actions">
            <slot name="actions" :item="item" />
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>