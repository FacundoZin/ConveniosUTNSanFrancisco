using APIconvenios.Domain.Enums;
using APIconvenios.Domain.Entities;

namespace APIconvenios.Domain.Extensions
{
    public static class AreaExtensions
    {
        public static List<Area> GetAreasEfectivas(this ConvenioEspecifico convenio)
        {
            var areasManuales = convenio.CarrerasInvolucradas ?? [];
            var areasDeInvolucrados = convenio.Involucrados?
                .Where(i => i.IdCarrera.HasValue && i.RolInvolucrado != Roles.Externo && i.Carrera != null)
                .Select(i => i.Carrera!)
                ?? Enumerable.Empty<Area>();

            return areasManuales
                .Concat(areasDeInvolucrados)
                .GroupBy(area => area.Id)
                .Select(group => group.First())
                .OrderBy(area => area.Nombre)
                .ToList();
        }
    }
}
