import assert from 'node:assert/strict'
import test from 'node:test'
import { formatUtcYear } from '../src/utils/dates.js'

test('formatUtcYear: date-time at the start of a year preserves the calendar year', () => {
  assert.equal(formatUtcYear('1980-01-01T00:00:00'), 1980)
})

test('formatUtcYear: invalid and missing values use the fallback', () => {
  assert.equal(formatUtcYear('not-a-date'), '----')
  assert.equal(formatUtcYear(null, ''), '')
})
