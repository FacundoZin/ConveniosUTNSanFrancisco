using System.Threading.Tasks;
using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Archivo;
using APIconvenios.Application.Contracts.DTOs.ConvenioMarco;
using APIconvenios.Application.Contracts.DTOs.Empresa;
using APIconvenios.Application.Validation;
using APIconvenios.Application.Abstractions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace APIconvenios.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Secretario")]
    public class ConveniosMarcosController : ControllerBase
    {
        private readonly IConvenioMarcoService _ConvenioService;
        public ConveniosMarcosController(IConvenioMarcoService convenioservice)
        {
            _ConvenioService = convenioservice;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllConveniosMarcos()
        {
            var result = await _ConvenioService.GetAllConveniosMarcos();
            if (!result.Exit)
                return StatusCode(result.Errorcode, result.Errormessage);

            return Ok(result.Data);
        }

        [HttpGet("opciones")]
        public async Task<IActionResult> GetConveniosMarcosPaginado(
            [FromQuery] int pagina = 1,
            [FromQuery] int cantidad = 10,
            [FromQuery] string? busqueda = null)
        {
            var result = await _ConvenioService.GetConveniosMarcosPaginado(pagina, cantidad, busqueda);
            if (!result.Exit)
                return StatusCode(result.Errorcode, result.Errormessage);

            return Ok(result.Data);
        }

        [HttpGet("opciones/{id:int}")]
        public async Task<IActionResult> GetOpcionConvenioMarco([FromRoute] int id)
        {
            var result = await _ConvenioService.GetOpcionConvenioMarco(id);
            if (!result.Exit)
                return StatusCode(result.Errorcode, result.Errormessage);

            return Ok(result.Data);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> VerConvenioMarcoCompleto([FromRoute] int id)
        {
            var result = await _ConvenioService.ObtenerConvenioMarcoCompleto(id);

            if (!result.Exit) return StatusCode(result.Errorcode, result.Errormessage);

            return Ok(result.Data);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> BorrarConvenioMarco([FromRoute] int id)
        {
            var result = await _ConvenioService.BorrarConvenioMarco(id);

            if (!result.Exit) return StatusCode(result.Errorcode, result.Errormessage);

            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarConvenioMarco([FromBody] UpdateConvenioMarcoRequetsDto Dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _ConvenioService.ActualizarConvenioMarco(Dto);

            if (!result.Exit) return StatusCode(result.Errorcode, result.Errormessage);

            return Ok();
        }

        [HttpPatch("{id:int}/reactivar")]
        public async Task<IActionResult> ReactivarConvenioMarco(
            [FromRoute] int id,
            [FromBody] ReactivarConvenioMarcoDto dto)
        {
            var result = await _ConvenioService.ReactivarConvenioMarco(id, dto);

            if (!result.Exit) return StatusCode(result.Errorcode, result.Errormessage);

            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> CargarConvenio([FromBody] CargarConvenioMarcoRequestDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _ConvenioService.CargarConvenioMarco(dto);

            if (!result.Exit) return StatusCode(result.Errorcode, result.Errormessage);

            return Created(string.Empty, result.Data);
        }

        [HttpGet("{numeroConvenio}")]
        public async Task<IActionResult> GetIdConvenioMarco([FromRoute] string numeroConvenio)
        {
            var result = await _ConvenioService.GetIdByNumeroConvenio(numeroConvenio);

            if (!result.Exit) return StatusCode(result.Errorcode, result.Errormessage);

            return Ok(result.Data);
        }

        [HttpPatch("{idConvenioMarco:int}/desvincular-empresa")]
        public async Task<IActionResult> DesvincularEmpresa(int idConvenioMarco)
        {
            var result = await _ConvenioService.DesvincularEmpresa(idConvenioMarco);

            if (!result.Exit) return StatusCode(result.Errorcode, result.Errormessage);

            return NoContent();
        }

        [HttpPatch("{idConvenioMarco:int}/especificos/{idConvenioEspecifico:int}/desvincular")]
        public async Task<IActionResult> DesvincularConvenioEspecifico(int idConvenioMarco, int idConvenioEspecifico)
        {
            var result = await _ConvenioService.DesvincularEspecifico(idConvenioMarco, idConvenioEspecifico);

            if (!result.Exit) return StatusCode(result.Errorcode, result.Errormessage);

            return NoContent();
        }

        [HttpGet("archivos/{idConvenio:int}")]
        public async Task<IActionResult> ObtenerArchivosPorConvenioMarco([FromRoute] int idConvenio)
        {
            var result = await _ConvenioService.ObtenerArchivosDeConvenioMarco(idConvenio);

            if (!result.Exit)
                return StatusCode(result.Errorcode, result.Errormessage);

            return Ok(result.Data);
        }
    }
}

