import { computed, ref, toValue } from 'vue'

function compareValues(left, right) {
  if (left == null && right == null) return 0
  if (left == null) return 1
  if (right == null) return -1

  const leftValue = typeof left === 'string' ? left.toLocaleLowerCase() : left
  const rightValue = typeof right === 'string' ? right.toLocaleLowerCase() : right

  if (leftValue < rightValue) return -1
  if (leftValue > rightValue) return 1
  return 0
}

export function useSortableTable(items, columns, defaultSort) {
  const sortKey = ref(defaultSort.key)
  const sortDirection = ref(defaultSort.direction)

  const sortedItems = computed(() => {
    const column = toValue(columns)[sortKey.value]
    if (!column) return toValue(items)

    return [...toValue(items)].sort((left, right) => {
      const comparison = compareValues(column(left), column(right))
      return sortDirection.value === 'asc' ? comparison : -comparison
    })
  })

  function toggleSort(key) {
    if (sortKey.value === key) {
      sortDirection.value = sortDirection.value === 'asc' ? 'desc' : 'asc'
      return
    }

    sortKey.value = key
    sortDirection.value = 'asc'
  }

  function ariaSort(key) {
    if (sortKey.value !== key) return 'none'
    return sortDirection.value === 'asc' ? 'ascending' : 'descending'
  }

  function sortIndicator(key) {
    if (sortKey.value !== key) return '↕'
    return sortDirection.value === 'asc' ? '↑' : '↓'
  }

  return {
    sortedItems,
    toggleSort,
    ariaSort,
    sortIndicator,
  }
}
