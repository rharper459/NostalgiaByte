<script setup>
import { reactive, watch } from 'vue'
import PixelInput from '../atom/PixelInput.vue'
import FormField from '../molecule/FormField.vue'
import FormActions from '../molecule/FormActions.vue'

const props = defineProps({
  modelValue: { type: Object, required: true },
  manufacturers: { type: Array, required: true },
  locations: { type: Array, default: () => [] },
  serverErrors: { type: Object, default: () => ({}) },
  loading: Boolean,
  mode: { type: String, default: 'create' },
})
const emit = defineEmits(['submit', 'cancel', 'clear-server-errors'])
const form = reactive({})
const errors = reactive({})

watch(() => props.modelValue, (value) => {
  Object.assign(form, value, {
    latitude: value.latitude == null ? '' : String(value.latitude),
    longitude: value.longitude == null ? '' : String(value.longitude),
    validFromDate: value.validFromDate ? String(value.validFromDate).slice(0, 10) : '',
    validToDate: value.validToDate ? String(value.validToDate).slice(0, 10) : '',
    description: value.description ?? '',
  })
}, { immediate: true })

function submitForm() {
  Object.keys(errors).forEach((key) => delete errors[key])
  if (!Number.isInteger(Number(form.manufacturerID)) || Number(form.manufacturerID) < 1) errors.manufacturerID = 'SELECT A MANUFACTURER.'
  if (!form.name?.trim() || form.name.trim().length > 200) errors.name = 'ENTER A NAME OF UP TO 200 CHARACTERS.'
  if (form.latitude === '' || !Number.isFinite(Number(form.latitude)) || Number(form.latitude) < -90 || Number(form.latitude) > 90) errors.latitude = 'LATITUDE MUST BE BETWEEN -90 AND 90.'
  if (form.longitude === '' || !Number.isFinite(Number(form.longitude)) || Number(form.longitude) < -180 || Number(form.longitude) > 180) errors.longitude = 'LONGITUDE MUST BE BETWEEN -180 AND 180.'
  if (form.description?.length > 2000) errors.description = 'DESCRIPTION MUST BE 2000 CHARACTERS OR LESS.'
  if (form.validFromDate && form.validToDate && form.validToDate < form.validFromDate) errors.validToDate = 'END DATE CANNOT BE BEFORE THE START DATE.'
  if (form.isPrimary && !form.validToDate && props.locations.some((location) =>
    Number(location.manufacturerID) === Number(form.manufacturerID) &&
    Number(location.id) !== Number(props.modelValue.id) && location.isPrimary && !location.validToDate)) {
    errors.isPrimary = 'THIS MANUFACTURER ALREADY HAS A CURRENT PRIMARY LOCATION.'
  }
  if (Object.keys(errors).length) return

  emit('submit', {
    manufacturerID: Number(form.manufacturerID),
    name: form.name.trim(),
    latitude: Number(form.latitude),
    longitude: Number(form.longitude),
    isPrimary: Boolean(form.isPrimary),
    validFromDate: form.validFromDate || null,
    validToDate: form.validToDate || null,
    description: form.description?.trim() || null,
  })
}
</script>

<template>
  <form class="resource-form" novalidate @submit.prevent="submitForm" @input="emit('clear-server-errors')" @change="emit('clear-server-errors')">
    <div class="resource-form__grid">
      <FormField label="MANUFACTURER *" :error="errors.manufacturerID || serverErrors.manufacturerID">
        <select v-model="form.manufacturerID" class="pixel-input" required>
          <option value="" disabled>SELECT MANUFACTURER</option>
          <option v-for="manufacturer in manufacturers" :key="manufacturer.id" :value="manufacturer.id">{{ manufacturer.name }}</option>
        </select>
      </FormField>
      <FormField label="LOCATION NAME *" :error="errors.name || serverErrors.name">
        <PixelInput id="location-name" v-model="form.name" maxlength="200" required />
      </FormField>
      <FormField label="LATITUDE *" :error="errors.latitude || serverErrors.latitude">
        <PixelInput id="location-latitude" v-model="form.latitude" type="number" min="-90" max="90" step="any" required />
      </FormField>
      <FormField label="LONGITUDE *" :error="errors.longitude || serverErrors.longitude">
        <PixelInput id="location-longitude" v-model="form.longitude" type="number" min="-180" max="180" step="any" required />
      </FormField>
      <FormField label="VALID FROM" :error="errors.validFromDate || serverErrors.validFromDate">
        <PixelInput id="location-valid-from" v-model="form.validFromDate" type="date" />
      </FormField>
      <FormField label="VALID TO" :error="errors.validToDate || serverErrors.validToDate">
        <PixelInput id="location-valid-to" v-model="form.validToDate" type="date" />
      </FormField>
      <FormField label="DESCRIPTION" :error="errors.description || serverErrors.description">
        <textarea v-model="form.description" class="pixel-input" maxlength="2000" rows="4" />
      </FormField>
      <FormField label="PRIMARY LOCATION" :error="errors.isPrimary || serverErrors.isPrimary">
        <input v-model="form.isPrimary" type="checkbox">
      </FormField>
    </div>
    <FormActions :loading="loading" :mode="mode" @cancel="emit('cancel')" />
  </form>
</template>