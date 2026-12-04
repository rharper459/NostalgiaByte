import assert from 'node:assert/strict'
import test from 'node:test'
import { parseApiError } from '../src/api/errors.js'

test('parseApiError: conflict preserves details and maps API fields to form keys', () => {
  // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
  const error = {
    response: {
      status: 409,
      data: {
        detail: 'Name already exists.',
        code: 'console_name_exists',
        traceId: 'trace-1',
        errors: {
          Name: ['Name already exists.'],
          ManufacturerId: ['Select a manufacturer.'],
          '$.ReleaseDate': ['Invalid date.'],
        },
      },
    },
  }

  // Act: Invokes the method under test with the arranged parameters.
  const parsed = parseApiError(error)

  // Assert: Verifies that the action of the method under test behaves as expected.
  assert.equal(parsed.message, 'Name already exists.')
  assert.equal(parsed.code, 'console_name_exists')
  assert.equal(parsed.traceId, 'trace-1')
  assert.deepEqual(parsed.fields, { name: 'Name already exists.', manufacturerId: 'Select a manufacturer.', releaseDate: 'Invalid date.' })
})

test('parseApiError: unauthenticated response asks the user to sign in', () => {
  // Act
  const parsed = parseApiError({ response: { status: 401 } })

  // Assert
  assert.match(parsed.message, /Sign in/)
})

test('parseApiError: forbidden response explains the missing permission', () => {
  // Act
  const parsed = parseApiError({ response: { status: 403 } })

  // Assert
  assert.match(parsed.message, /permission/)
})

test('parseApiError: timeout warns the user to check the result', () => {
  // Act
  const aborted = parseApiError({ code: 'ECONNABORTED' })
  const timedOut = parseApiError({ code: 'ETIMEDOUT' })

  // Assert
  assert.match(aborted.message, /timed out/)
  assert.match(timedOut.message, /Check the result/)
})

test('parseApiError: missing response reports a connection failure', () => {
  // Act
  const parsed = parseApiError({})

  // Assert
  assert.match(parsed.message, /connection/)
})

test('parseApiError: unexpected server errors do not expose details', () => {
  // Act
  const parsed = parseApiError({ response: { status: 500, data: { detail: 'sensitive details' } } })

  // Assert
  assert.doesNotMatch(parsed.message, /sensitive details/)
})

test('parseApiError: malformed field errors are ignored', () => {
  // Arrange
  const error = {
    response: {
      status: 400,
      data: {
        title: 'Invalid request',
        errors: { Name: [null, 'Name is required.'], UnitsSold: [42], '': 'Invalid' },
      },
    },
  }

  // Act
  const parsed = parseApiError(error)

  // Assert
  assert.equal(parsed.message, 'Invalid request')
  assert.deepEqual(parsed.fields, { name: 'Name is required.' })
})

test('parseApiError: empty response uses a generic message', () => {
  // Act
  const parsed = parseApiError({ response: { status: 400 } })

  // Assert
  assert.equal(parsed.message, 'The request could not be completed.')
  assert.deepEqual(parsed.fields, {})
})