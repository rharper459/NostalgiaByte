import assert from 'node:assert/strict'
import test from 'node:test'
import { parseApiError } from '../src/api/errors.js'

test('preserves conflict details and maps API fields to form keys', () => {
  const parsed = parseApiError({ response: { status: 409, data: {
    detail: 'Name already exists.', code: 'console_name_exists', traceId: 'trace-1',
    errors: { Name: ['Name already exists.'], ManufacturerID: ['Select a manufacturer.'], '$.ReleaseDate': ['Invalid date.'] },
  } } })
  assert.equal(parsed.message, 'Name already exists.')
  assert.equal(parsed.code, 'console_name_exists')
  assert.equal(parsed.traceId, 'trace-1')
  assert.deepEqual(parsed.fields, { name: 'Name already exists.', manufacturerID: 'Select a manufacturer.', releaseDate: 'Invalid date.' })
})

test('distinguishes authorization, timeouts, and network failures', () => {
  assert.match(parseApiError({ response: { status: 401 } }).message, /Sign in/)
  assert.match(parseApiError({ response: { status: 403 } }).message, /permission/)
  assert.match(parseApiError({ code: 'ECONNABORTED' }).message, /timed out/)
  assert.match(parseApiError({}).message, /connection/)
})

test('does not expose unexpected server error details', () => {
  const parsed = parseApiError({ response: { status: 500, data: { detail: 'sensitive details' } } })
  assert.doesNotMatch(parsed.message, /sensitive details/)
})