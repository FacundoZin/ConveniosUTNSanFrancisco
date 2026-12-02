using APIconvenios.Domain.Enums;

namespace APIconvenios.Application.Validation
{
    public static class ValidacionFechasConvenio
    {
        public static string? ValidarConvenioMarco(DateOnly? fechaFirma, DateOnly? fechaFin)
        {
            if (!fechaFirma.HasValue || !fechaFin.HasValue)
                return "Debe ingresar la fecha de firma y la fecha de fin.";

            if (fechaFirma > fechaFin)
                return "La fecha de firma no puede ser posterior a la fecha de fin.";

            return null;
        }

        public static string? ValidarConvenioEspecifico(
            DateOnly? fechaFirma,
            DateOnly? fechaInicioActividades,
            DateOnly? fechaFin)
        {
            if (!fechaFirma.HasValue || !fechaInicioActividades.HasValue || !fechaFin.HasValue)
                return "Debe ingresar la fecha de firma, el inicio de actividades y la fecha de fin.";

            if (fechaFirma > fechaFin)
                return "La fecha de firma no puede ser posterior a la fecha de fin.";

            if (fechaInicioActividades < fechaFirma)
                return "La fecha de inicio de actividades no puede ser anterior a la fecha de firma.";

            if (fechaInicioActividades > fechaFin)
                return "La fecha de inicio de actividades no puede ser posterior a la fecha de fin.";

            return null;
        }

        public static string? ValidarReactivacionConvenioMarco(
            DateOnly? fechaFirma,
            DateOnly? fechaFin,
            DateOnly? fechaFirmaActual,
            DateOnly fechaActual)
        {
            var errorFechas = ValidarConvenioMarco(fechaFirma, fechaFin);
            if (errorFechas != null)
                return errorFechas;

            if (fechaFirmaActual.HasValue && fechaFirma <= fechaFirmaActual)
                return "La nueva fecha de firma debe ser posterior a la fecha de firma anterior.";

            if (fechaFin <= fechaActual)
                return "La nueva fecha de fin debe ser posterior a hoy.";

            return null;
        }

        public static string? ValidarReactivacionConvenioEspecifico(
            DateOnly? fechaFirma,
            DateOnly? fechaInicioActividades,
            DateOnly? fechaFin,
            DateOnly? fechaFirmaActual,
            DateOnly? fechaInicioActividadesActual,
            DateOnly fechaActual)
        {
            var errorFechas = ValidarConvenioEspecifico(fechaFirma, fechaInicioActividades, fechaFin);
            if (errorFechas != null)
                return errorFechas;

            if (fechaFirmaActual.HasValue && fechaFirma <= fechaFirmaActual)
                return "La nueva fecha de firma debe ser posterior a la fecha de firma anterior.";

            if (fechaInicioActividadesActual.HasValue &&
                fechaInicioActividades <= fechaInicioActividadesActual)
                return "La nueva fecha de inicio de actividades debe ser posterior a la fecha de inicio anterior.";

            if (fechaFin <= fechaActual)
                return "La nueva fecha de fin debe ser posterior a hoy.";

            return null;
        }

        public static EstadoConvenio DeterminarEstado(DateOnly fechaFirma, DateOnly fechaActual)
        {
            return fechaFirma > fechaActual ? EstadoConvenio.Borrador : EstadoConvenio.Vigente;
        }
    }
}
