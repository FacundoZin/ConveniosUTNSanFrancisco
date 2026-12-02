using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Involucrado;
using APIconvenios.Application.Abstractions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIconvenios.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Secretario")]
    public class InvolucradosController : ControllerBase
    {
        private readonly IInvolucradosService _InvolucradosService;

        public InvolucradosController(IInvolucradosService involucradosService)
        {
            _InvolucradosService = involucradosService;
        }

        [HttpPost("validate")]
        public async Task<IActionResult> ValidateInvolucrado([FromBody] ValidateInvolucradoDto dto)
        {
            var result = await _InvolucradosService.ValidateInvolucrado(dto);
            return ToActionResult(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllInvolucrados()
        {
            var result = await _InvolucradosService.GetAllInvolucrados();
            return ToActionResult(result);
        }

        [HttpGet("available/{idConvenio:int}")]
        public async Task<IActionResult> GetAvailableInvolucrados(int idConvenio)
        {
            var result = await _InvolucradosService.GetAvailableInvolucrados(idConvenio);
            return ToActionResult(result);
        }

        [HttpGet("area/{areaId:int}")]
        public async Task<IActionResult> GetInvolucradosByArea(int areaId)
        {
            var result = await _InvolucradosService.GetInvolucradosByArea(areaId);
            return ToActionResult(result);
        }

        private IActionResult ToActionResult<T>(Result<T> result)
            => result.Exit
                ? Ok(result.Data)
                : StatusCode(result.Errorcode, result.Errormessage);
    }
}
