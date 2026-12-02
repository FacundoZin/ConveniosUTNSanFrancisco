using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Archivo;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Domain.Entities;

namespace APIconvenios.Application.Abstractions.Services
{
    public interface IConveniosDocumentManager
    {
        Task<Result<viewArchivoDto>> UploadDocuemnt(InsertArchivoDto archivoDto);
        Task<Result<ConvenioFileContentDto>> DownloadDocument(int idconvenio);
        Task<Result<bool>> DeleteDocument(int idconvenio);
    }
}
