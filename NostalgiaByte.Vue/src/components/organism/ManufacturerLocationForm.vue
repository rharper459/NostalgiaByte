<script setup>
import { reactive, watch } from 'vue'
import PixelButton from '../atom/PixelButton.vue'
import PixelInput from '../atom/PixelInput.vue'

const props = defineProps({
  modelValue: { type: Object, required: true },
  manufacturers: { type: Array, required: true },
  locations: { type: Array, default: () => [] },
  loading: Boolean,
  mode: { type: String, default: 'create' },
})
const emit = defineEmits(['submit', 'cancel'])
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
  <form class="resource-form" @submit.prevent="submitForm">
    <div class="resource-form__grid">
      <label class="resource-form__field">
        <span>MANUFACTURER *</span>
        <select v-model="form.manufacturerID" class="pixel-input" required>
          <option value="" disabled>SELECT MANUFACTURER</option>
          <option v-for="manufacturer in manufacturers" :key="manufacturer.id" :value="manufacturer.id">{{ manufacturer.name }}</option>
        </select>
        <small v-if="errors.manufacturerID" class="field-error">{{ errors.manufacturerID }}</small>
      </label>
      <label class="resource-form__field">
        <span>LOCATION NAME *</span>
        <PixelInput id="location-name" v-model="form.name" maxlength="200" required />
        <small v-if="errors.name" class="field-error">{{ errors.name }}</small>
      </label>
      <label class="resource-form__field">
        <span>LATITUDE *</span>
        <PixelInput id="location-latitude" v-model="form.latitude" type="number" min="-90" max="90" step="any" required />
        <small v-if="errors.latitude" class="field-error">{{ errors.latitude }}</small>
      </label>
      <label class="resource-form__field">
        <span>LONGITUDE *</span>
        <PixelInput id="location-longitude" v-model="form.longitude" type="number" min="-180" max="180" step="any" required />
        <small v-if="errors.longitude" class="field-error">{{ errors.longitude }}</small>
      </label>
      <label class="resource-form__field">
        <span>VALID FROM</span>
        <PixelInput id="location-valid-from" v-model="form.validFromDate" type="date" />
      </label>
      <label class="resource-form__field">
        <span>VALID TO</span>
        <PixelInput id="location-valid-to" v-model="form.validToDate" type="date" />
        <small v-if="errors.validToDate" class="field-error">{{ errors.validToDate }}</small>
      </label>
      <label class="resource-form__field">
        <span>DESCRIPTION</span>
        <textarea v-model="form.description" class="pixel-input" maxlength="2000" rows="4" />
        <small v-if="errors.description" class="field-error">{{ errors.description }}</small>
      </label>
      <label class="resource-form__field">
        <span>PRIMARY LOCATION</span>
        <input v-model="form.isPrimary" type="checkbox">
        <small v-if="errors.isPrimary" class="field-error">{{ errors.isPrimary }}</small>
      </label>
    </div>
    <div class="resource-form__actions">
      <PixelButton type="submit" variant="primary" :disabled="loading">{{ loading ? 'SAVING...' : mode === 'edit' ? 'UPDATE RECORD' : 'ADD RECORD' }}</PixelButton>
      <PixelButton type="button" variant="secondary" :disabled="loading" @click="emit('cancel')">CANCEL</PixelButton>
    </div>
  </form>
</template>