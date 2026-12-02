const CUIT_WEIGHTS = [5, 4, 3, 2, 7, 6, 5, 4, 3, 2]
const CUIT_FORMAT = /^(?:\d{11}|\d{2}-\d{8}-\d)$/

export const getCuitValidationError = (cuit: string | null | undefined): string | null => {
  if (cuit == null || cuit === '') return null

  if (!CUIT_FORMAT.test(cuit)) {
    return 'El CUIT debe tener 11 dígitos y puede ingresarse con o sin guiones (00-00000000-0).'
  }

  const digits = cuit.replace(/-/g, '')
  const sum = CUIT_WEIGHTS.reduce(
    (total, weight, index) => total + Number(digits[index]) * weight,
    0,
  )
  const remainder = sum % 11
  const checkDigit = remainder === 0 ? 0 : remainder === 1 ? 9 : 11 - remainder

  return Number(digits[10]) === checkDigit ? null : 'El CUIT no tiene un dígito verificador válido.'
}

export const getEmpresaTelefonoValidationError = (
  telefono: string | null | undefined,
): string | null => {
  if (telefono == null || telefono === '' || /^\d+$/.test(telefono)) return null

  return 'El teléfono solo puede contener números, sin espacios ni símbolos.'
}
