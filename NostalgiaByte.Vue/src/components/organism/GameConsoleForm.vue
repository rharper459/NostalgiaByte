<script setup>
import { reactive, watch } from 'vue'
import { dateInputValue } from '../../utils/dates'
import PixelInput from '../atom/PixelInput.vue'
import FormField from '../molecule/FormField.vue'
import FormActions from '../molecule/FormActions.vue'

const props = defineProps({
  modelValue: {
    type: Object,
    required: true,
  },
  manufacturers: {
    type: Array,
    default: () => [],
  },
  serverErrors: { type: Object, default: () => ({}) },
  loading: {
    type: Boolean,
    default: false,
  },
  mode: {
    type: String,
    default: 'create',
  },
})

const emit = defineEmits(['submit', 'cancel', 'clear-server-errors'])
const form = reactive({
  name: '',
  manufacturerId: '',
  releaseDate: '',
  consoleGeneration: 1,
  unitsSold: 0,
  description: '',
  discontinuedDate: '',
})
const errors = reactive({})

function syncForm(value) {
  Object.assign(form, {
    name: value.name ?? '',
    manufacturerId: value.manufacturerId ?? '',
    releaseDate: dateInputValue(value.releaseDate),
    consoleGeneration: value.consoleGeneration ?? 1,
    unitsSold: value.unitsSold ?? 0,
    description: value.description ?? '',
    discontinuedDate: dateInputValue(value.discontinuedDate),
  })
}

watch(() => props.modelValue, syncForm, { immediate: true, deep: true })

function validate() {
  Object.keys(errors).forEach((key) => delete errors[key])

  if (!form.name.trim()) errors.name = 'CONSOLE NAME IS REQUIRED.'
  if (form.name.trim().length > 100) errors.name = 'CONSOLE NAME IS TOO LONG.'
  if (!Number(form.manufacturerId)) errors.manufacturerId = 'SELECT A MANUFACTURER.'
  if (!form.releaseDate) errors.releaseDate = 'RELEASE DATE IS REQUIRED.'
  const manufacturer = props.manufacturers.find((item) => item.id === Number(form.manufacturerId))
  if (form.releaseDate && manufacturer?.foundedDate && form.releaseDate < dateInputValue(manufacturer.foundedDate)) {
    errors.releaseDate = 'RELEASE DATE CANNOT BE BEFORE THE MANUFACTURER WAS FOUNDED.'
  }
  if (form.releaseDate && form.discontinuedDate && form.discontinuedDate < form.releaseDate) {
    errors.discontinuedDate = 'DISCONTINUATION DATE CANNOT BE BEFORE THE RELEASE DATE.'
  }
  if (!Number.isInteger(Number(form.consoleGeneration)) || Number(form.consoleGeneration) < 1) {
    errors.consoleGeneration = 'GENERATION MUST BE 1 OR HIGHER.'
  }
  if (!Number.isInteger(Number(form.unitsSold)) || Number(form.unitsSold) < 0) {
    errors.unitsSold = 'UNITS SOLD CANNOT BE NEGATIVE.'
  }
  if (form.description.length > 1000) errors.description = 'DESCRIPTION IS TOO LONG.'

  return Object.keys(errors).length === 0
}

function submitForm() {
  if (!validate()) return

  emit('submit', {
    name: form.name.trim(),
    manufacturerId: Number(form.manufacturerId),
    releaseDate: form.releaseDate,
    consoleGeneration: Number(form.consoleGeneration),
    unitsSold: Number(form.unitsSold),
    description: form.description.trim() || null,
    discontinuedDate: form.discontinuedDate || null,
  })
}
</script>

<template>
  <form class="resource-form" novalidate @submit.prevent="submitForm" @input="emit('clear-server-errors')" @change="emit('clear-server-errors')">
    <div class="resource-form__grid">
      <FormField label="CONSOLE NAME *" :error="errors.name || serverErrors.name" wide>
        <PixelInput id="console-name" v-model="form.name" maxlength="100" required />
      </FormField>

      <FormField label="MANUFACTURER *" :error="errors.manufacturerId || serverErrors.manufacturerId">
        <select v-model="form.manufacturerId" class="pixel-input" required>
          <option value="" disabled>SELECT MAKER</option>
          <option v-for="manufacturer in manufacturers" :key="manufacturer.id" :value="manufacturer.id">
            {{ manufacturer.name }}
          </option>
        </select>
      </FormField>

      <FormField label="RELEASE DATE *" :error="errors.releaseDate || serverErrors.releaseDate">
        <PixelInput id="console-release-date" v-model="form.releaseDate" type="date" required />
      </FormField>

      <FormField label="CONSOLE GENERATION *" :error="errors.consoleGeneration || serverErrors.consoleGeneration">
        <PixelInput id="console-generation" v-model.number="form.consoleGeneration" type="number" min="1" required />
      </FormField>

      <FormField label="UNITS SOLD *" :error="errors.unitsSold || serverErrors.unitsSold">
        <PixelInput id="console-units-sold" v-model.number="form.unitsSold" type="number" min="0" required />
      </FormField>

      <FormField label="DISCONTINUED DATE" :error="errors.discontinuedDate || serverErrors.discontinuedDate">
        <PixelInput id="console-discontinued-date" v-model="form.discontinuedDate" type="date" />
      </FormField>

      <FormField label="DESCRIPTION" :error="errors.description || serverErrors.description" wide>
        <textarea v-model="form.description" class="pixel-input pixel-textarea" maxlength="1000" rows="5" />
      </FormField>
    </div>

    <FormActions :loading="loading" :mode="mode" @cancel="emit('cancel')" />
  </form>
</template>