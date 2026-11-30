import { globalEventBus, useToast } from 'vue-toastification'

const toast = useToast(globalEventBus)

export const clearToasts = () => toast.clear()

export const useAppToast = () => ({
  success: (...args: Parameters<typeof toast.success>) => {
    clearToasts()
    return toast.success(...args)
  },
  error: (...args: Parameters<typeof toast.error>) => {
    clearToasts()
    return toast.error(...args)
  },
  info: (...args: Parameters<typeof toast.info>) => {
    clearToasts()
    return toast.info(...args)
  },
  warning: (...args: Parameters<typeof toast.warning>) => {
    clearToasts()
    return toast.warning(...args)
  },
})
