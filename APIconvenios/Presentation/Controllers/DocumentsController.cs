using APIconvenios.Application.Contracts.DTOs.Archivo;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Abstractions.Services;
using APIconvenios.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIconvenios.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Secretario")]
    public class DocumentsController : ControllerBase
    {
        private readonly IConveniosDocumentManager _ConvenioDocumentsManager;
        public DocumentsController(IConveniosDocumentManager documentsManager)
        {
            _ConvenioDocumentsManager = documentsManager;
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadDocument([FromForm] InsertArchivoDto Dto)
        {
            var result = await _ConvenioDocumentsManager.UploadDocuemnt(Dto);

            if (!result.Exit)
                return StatusCode(result.Errorcode, result.Errormessage);

            return StatusCode(201, result.Data);
        }

        [HttpGet("{idDocumento:int}")]
        public async Task<IActionResult> DownloadDocument(int idDocumento)
        {
            var result = await _ConvenioDocumentsManager.DownloadDocument(idDocumento);

            if (!result.Exit)
                return StatusCode(result.Errorcode, result.Errormessage);

            var fileContent = result.Data;
            return File(fileContent.Bytes, fileContent.ContentType, fileContent.FileName);
        }

        [HttpDelete("{idDocumento:int}")]
        public async Task<IActionResult> DeleteDocument(int idDocumento)
        {
            var result = await _ConvenioDocumentsManager.DeleteDocument(idDocumento);

            if (!result.Exit)
                return StatusCode(result.Errorcode, result.Errormessage);

            return NoContent();
        }
    }
}
