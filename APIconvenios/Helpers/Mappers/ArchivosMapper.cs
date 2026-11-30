using APIconvenios.DTOs.Archivo;
using APIconvenios.Models;

namespace APIconvenios.Helpers.Mappers
{
    public static class ArchivosMapper
    {
        public static ArchivosAdjuntos ToModel(this InsertArchivoDto archivoDto, string rutaArchivo, string nombreArchivo, string contentType)
        {
            return new ArchivosAdjuntos
            {
                NombreArchivo = nombreArchivo,
                ConvenioMarcoId = archivoDto.ConvenioMarcoId,
                ConvenioEspecificoId = archivoDto.ConvenioEspecificoId,
                RutaArchivo = rutaArchivo,
                ContentType = contentType
            };
        }

        public static viewArchivoDto ToViewDto(this ArchivosAdjuntos archivo)
        {
            return new viewArchivoDto
            {
                IdArchivo = archivo.Id,
                NombreArchivo = archivo.NombreArchivo
            };
        }
    }
}
