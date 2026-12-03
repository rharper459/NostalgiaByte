<script setup>
import { onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { LngLatBounds, Map, Marker, NavigationControl, Popup, setWorkerUrl } from 'maplibre-gl'
import 'maplibre-gl/dist/maplibre-gl.css'
import workerUrl from 'maplibre-gl/dist/maplibre-gl-worker.mjs?worker&url'

setWorkerUrl(workerUrl)

const props = defineProps({ locations: { type: Array, required: true } })
const mapElement = ref(null)
const mapError = ref(false)
let map
let markers = []

function addText(parent, tag, text) {
  const element = document.createElement(tag)
  element.textContent = text
  parent.appendChild(element)
}

function updateMarkers() {
  if (!map) return
  markers.forEach((marker) => marker.remove())
  markers = []
  const bounds = new LngLatBounds()

  props.locations.forEach((location) => {
    const latitude = Number(location.latitude)
    const longitude = Number(location.longitude)
    if (location.latitude == null || location.longitude == null || !Number.isFinite(latitude) || !Number.isFinite(longitude) || Math.abs(latitude) > 90 || Math.abs(longitude) > 180) return

    const coordinates = [longitude, latitude]
    const content = document.createElement('div')
    content.className = 'location-popup'
    addText(content, 'strong', location.manufacturerName)
    addText(content, 'p', location.name)
    const consoleCount = Number(location.totalConsolesCount)
    addText(content, 'p', `CONSOLES: ${Number.isFinite(consoleCount) ? consoleCount : 0}`)
    if (location.isPrimary) addText(content, 'p', 'PRIMARY LOCATION')
    if (location.description) addText(content, 'p', location.description)

    const button = document.createElement('button')
    button.type = 'button'
    button.className = 'location-marker'
    button.setAttribute('aria-label', `${location.manufacturerName}: ${location.name}`)
    const popup = new Popup({ offset: 18 }).setDOMContent(content)
    markers.push(new Marker({ element: button }).setLngLat(coordinates).setPopup(popup).addTo(map))
    bounds.extend(coordinates)
  })

  if (markers.length) map.fitBounds(bounds, { padding: 55, maxZoom: 5, duration: 0 })
}

onMounted(() => {
  try {
    map = new Map({
      container: mapElement.value,
      style: import.meta.env.VITE_MAP_STYLE_URL || 'https://tiles.stadiamaps.com/styles/alidade_smooth_dark.json',
      center: [0, 25],
      zoom: 1.4,
    })
    map.addControl(new NavigationControl({ showCompass: false }), 'top-right')
    map.on('error', () => { mapError.value = true })
    map.on('style.load', () => {
      for (const layer of map.getStyle().layers) {
        if (layer.type === 'background') map.setPaintProperty(layer.id, 'background-color', '#07120c')
        if (layer.type === 'fill' && layer['source-layer'] === 'water') map.setPaintProperty(layer.id, 'fill-color', '#071925')
        if (layer.type === 'line' && layer['source-layer'] === 'boundary') map.setPaintProperty(layer.id, 'line-color', '#4b9468')
      }
    })
    updateMarkers()
  } catch {
    mapError.value = true
  }
})

watch(() => props.locations, updateMarkers)
onBeforeUnmount(() => {
  markers.forEach((marker) => marker.remove())
  map?.remove()
})
</script>

<template>
  <div v-if="mapError" class="error-panel" role="alert">MAP DATA COULD NOT BE LOADED. CHECK YOUR CONNECTION OR MAP PROVIDER CONFIGURATION.</div>
  <div ref="mapElement" class="location-map" aria-label="Map of manufacturer locations" />
</template>