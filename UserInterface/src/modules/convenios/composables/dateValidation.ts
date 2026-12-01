type DateValue = string | null | undefined

export interface MarcoDateErrors {
  fechaFirma: string
  fechaFin: string
}

export interface EspecificoDateErrors {
  fechaFirma: string
  fechaInicioActividades: string
  fechaFin: string
}

export const getMarcoDateErrors = (
  fechaFirma: DateValue,
  fechaFin: DateValue,
): MarcoDateErrors => {
  const fechasIncompatibles = Boolean(fechaFirma && fechaFin && fechaFirma > fechaFin)

  return {
    fechaFirma: fechasIncompatibles
      ? 'La fecha de firma no puede ser posterior a la fecha de fin.'
      : '',
    fechaFin: fechasIncompatibles
      ? 'La fecha de fin no puede ser anterior a la fecha de firma.'
      : '',
  }
}

export const getEspecificoDateErrors = (
  fechaFirma: DateValue,
  fechaInicioActividades: DateValue,
  fechaFin: DateValue,
): EspecificoDateErrors => {
  const firmaPosteriorAFin = Boolean(fechaFirma && fechaFin && fechaFirma > fechaFin)
  const inicioPosteriorAFin = Boolean(
    fechaInicioActividades && fechaFin && fechaInicioActividades > fechaFin,
  )
  const inicioAnteriorAFirma = Boolean(
    fechaFirma && fechaInicioActividades && fechaInicioActividades < fechaFirma,
  )

  return {
    fechaFirma: firmaPosteriorAFin
      ? 'La fecha de firma no puede ser posterior a la fecha de fin.'
      : '',
    fechaInicioActividades: inicioPosteriorAFin
      ? 'La fecha de inicio no puede ser posterior a la fecha de fin.'
      : inicioAnteriorAFirma
        ? 'La fecha de inicio no puede ser anterior a la fecha de firma.'
        : '',
    fechaFin: firmaPosteriorAFin
      ? 'La fecha de fin no puede ser anterior a la fecha de firma.'
      : inicioPosteriorAFin
        ? 'La fecha de fin no puede ser anterior al inicio de actividades.'
        : '',
  }
}
