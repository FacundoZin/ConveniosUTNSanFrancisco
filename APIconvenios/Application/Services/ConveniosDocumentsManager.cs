using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Archivo;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Mappers;
using APIconvenios.Application.Abstractions.Services;
using APIconvenios.Domain.Entities;
using APIconvenios.Infrastructure.Persistence.UnitOfWork;

namespace APIconvenios.Application.Services
{
    public class ConveniosDocumentsManager : IConveniosDocumentManager
    {
        private const long MaxDocumentSizeInBytes = 10 * 1024 * 1024;
        private static readonly IReadOnlyDictionary<string, string> AllowedDocumentTypes =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [".pdf"] = "application/pdf",
                [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                [".xlsx"] = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                [".png"] = "image/png",
                [".jpg"] = "image/jpeg"
            };

        private readonly _UnitOfWork _UnitOfWork;
        private readonly string directorioArchivos;

        public ConveniosDocumentsManager(_UnitOfWork unitOfWork, IConfiguration configuration)
        {
            _UnitOfWork = unitOfWork;

            var configuredDocumentsPath = configuration["Storage:DocumentsPath"];
            if (!string.IsNullOrWhiteSpace(configuredDocumentsPath))
            {
                directorioArchivos = configuredDocumentsPath;
            }
            else
            {
                var dataDir = configuration["Storage:DataDir"];
                directorioArchivos = !string.IsNullOrWhiteSpace(dataDir)
                    ? Path.Combine(dataDir, "documents")
                    : @"C:\conveniosdocuments\";
            }
        }

        public async Task<Result<bool>> DeleteDocument(int idDocumento)
        {
            var archivo = await _UnitOfWork._ArchivosRepository.GetArchivo(idDocumento);
            if (archivo == null)
                return Result<bool>.Error("No se encontró el archivo en la base de datos", 404);

            try
            {
                if (File.Exists(archivo.RutaArchivo))
                {
                    File.Delete(archivo.RutaArchivo);
                }
                else
                {
                    Console.WriteLine($"El archivo físico no existe en la ruta: {archivo.RutaArchivo}");
                    return Result<bool>.Error("No se encontró el archivo en el servidor", 404);
                }
            }
            catch (Exception ex)
            {
                return Result<bool>.Error($"Error al eliminar el archivo físico: {ex.Message}", 500);
            }

            var exit = await _UnitOfWork._ArchivosRepository.DeleteArchivo(archivo);

            if (!exit)
                return Result<bool>.Error("El archivo no pudo ser eliminado de la base de datos", 500);

            return Result<bool>.Exito(true);
        }

        public async Task<Result<ConvenioFileContentDto>> DownloadDocument(int IdDocumento)
        {
            try
            {
                var archivo = await _UnitOfWork._ArchivosRepository.GetArchivo(IdDocumento);

                if (!File.Exists(archivo.RutaArchivo))
                    return Result<ConvenioFileContentDto>.Error("El archivo no se encuentra en el servidor", 404);


                byte[] fileBytes = await File.ReadAllBytesAsync(archivo.RutaArchivo);

                var fileContent = new ConvenioFileContentDto
                {
                    Bytes = fileBytes,
                    FileName = archivo.NombreArchivo,
                    ContentType = archivo.ContentType 
                };

                return Result<ConvenioFileContentDto>.Exito(fileContent);
            }
            catch (Exception ex)
            {
                return Result<ConvenioFileContentDto>.Error($"Lo sentimos, algo salio mal", 500);
            }
        }

        public async Task<Result<viewArchivoDto>> UploadDocuemnt(InsertArchivoDto archivoDto)
        {
            try
            {
                if (archivoDto.file == null || archivoDto.file.Length == 0)
                    return Result<viewArchivoDto>.Error("No se seleccionó ningún archivo para subir", 400);

                if (archivoDto.file.Length > MaxDocumentSizeInBytes)
                    return Result<viewArchivoDto>.Error("El archivo no puede superar los 10 MB", 400);

                var targetValidation = await ValidateDocumentTargetAsync(archivoDto);
                if (!targetValidation.Exit)
                    return Result<viewArchivoDto>.Error(targetValidation.Errormessage, targetValidation.Errorcode);

                var extensionArchivo = Path.GetExtension(archivoDto.file.FileName).ToLowerInvariant();
                var contentType = NormalizeContentType(archivoDto.file.ContentType);
                if (!AllowedDocumentTypes.TryGetValue(extensionArchivo, out var expectedContentType) ||
                    !string.Equals(contentType, expectedContentType, StringComparison.OrdinalIgnoreCase))
                    return Result<viewArchivoDto>.Error("Solo se permiten archivos PDF, DOCX, XLSX, PNG y JPG", 400);

                var nombreDocumento = Path.GetFileNameWithoutExtension(archivoDto.NombreArchivo.Trim());
                if (string.IsNullOrWhiteSpace(nombreDocumento) ||
                    nombreDocumento.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                    return Result<viewArchivoDto>.Error("El nombre del documento no es válido", 400);

                var nombreFinal = $"{nombreDocumento}{extensionArchivo}";
                if (await _UnitOfWork._ArchivosRepository.NameArchivoExist(nombreFinal))
                    return Result<viewArchivoDto>.Error($"Ya existe un archivo con el nombre {nombreFinal}, " +
                        $"porfavor cambie el nombre para que el documento sea unico ", 400);

                if (!Directory.Exists(directorioArchivos))
                {
                    try
                    {
                        Directory.CreateDirectory(directorioArchivos);
                    }
                    catch (Exception ex)
                    {
                        return Result<viewArchivoDto>.Error("Error al crear la carpeta de destino", 500);
                    }
                }

                var directorioSeguro = Path.GetFullPath(directorioArchivos);
                var nombreFisico = $"{Guid.NewGuid():N}{extensionArchivo}";
                var rutaCompleta = Path.GetFullPath(Path.Combine(directorioSeguro, nombreFisico));
                var prefijoDirectorio = Path.EndsInDirectorySeparator(directorioSeguro)
                    ? directorioSeguro
                    : directorioSeguro + Path.DirectorySeparatorChar;

                if (!rutaCompleta.StartsWith(prefijoDirectorio, StringComparison.OrdinalIgnoreCase))
                    return Result<viewArchivoDto>.Error("La ruta del documento no es válida", 400);

                var ArchivoCreado = await FileUploadTransaction(
                    archivoDto.ToModel(rutaCompleta, nombreFinal, contentType),
                    archivoDto.file,
                    rutaCompleta);

                if (ArchivoCreado == null)
                    return Result<viewArchivoDto>.Error("se produjo un error inesperado al cargar el documento en el servidor...",
                        500);

                return Result<viewArchivoDto>.Exito(ArchivoCreado.ToViewDto());
            }
            catch
            {
                return Result<viewArchivoDto>.Error("Error al cargar el documento del convenio", 500);
            }
        }

        private async Task<Result<bool>> ValidateDocumentTargetAsync(InsertArchivoDto archivoDto)
        {
            if (archivoDto.ConvenioMarcoId.HasValue == archivoDto.ConvenioEspecificoId.HasValue)
                return Result<bool>.Error("El documento debe pertenecer a un único convenio", 400);

            if (archivoDto.ConvenioMarcoId is int marcoId)
            {
                if (marcoId <= 0 || await _UnitOfWork._ConvenioMarcoRepository.GetByid(marcoId) == null)
                    return Result<bool>.Error("El convenio marco no existe", 404);
            }
            else if (archivoDto.ConvenioEspecificoId is int especificoId)
            {
                if (especificoId <= 0 || await _UnitOfWork._ConvenioEspecificoRepository.GetByid(especificoId) == null)
                    return Result<bool>.Error("El convenio específico no existe", 404);
            }

            return Result<bool>.Exito(true);
        }

        private static string NormalizeContentType(string contentType)
        {
            return contentType.Split(';', 2)[0].Trim();
        }


        private async Task<ArchivosAdjuntos?> FileUploadTransaction(ArchivosAdjuntos Archivo, IFormFile file, string RutaCompleta)
        {
            using (var transaction = await _UnitOfWork.BeginTransaction())
            {
                await _UnitOfWork._ArchivosRepository.InsertArchivo(Archivo);

                try
                {
                    using (var stream = new FileStream(RutaCompleta, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    await transaction.CommitAsync();

                    return Archivo;
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    return null;
                }
            }
        }
    }
}
