import { createResourceApi } from '@/api/createResourceApi.js'

export const gameConsolesApi = createResourceApi('/game-consoles')

export const getGameConsoles = gameConsolesApi.getAll
export const getGameConsole = gameConsolesApi.getById
export const createGameConsole = gameConsolesApi.create
export const updateGameConsole = gameConsolesApi.update
export const deleteGameConsole = gameConsolesApi.remove