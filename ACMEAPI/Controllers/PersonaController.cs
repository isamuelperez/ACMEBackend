using ACME.Application.Personas.Create.Judirica;
using ACME.Application.Personas.Create.Natural;
using ACME.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ACMEAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonaController : ControllerBase
    {
        private readonly IUnitOfWorkRepository _unitOfWork;
        public PersonaController(IUnitOfWorkRepository unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// TipoDocumento: Cedula de Ciudadanía - Tarjeta de Identidad - Pasaporte - Cedula de Extranjería
        /// </summary>

        [HttpPost("CreatePersonaNatural")]
        public async Task<ActionResult> Create(CreatePersonaNaturalRequest request)
        {
            var response = await new CreatePersonaNaturalCommand(_unitOfWork).Handle(request);
            if (response.Status == 201)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

        /// <summary>
        /// TipoEmpresa:Sociedad Anónima - Limitada - Sociedad Colectiva - etc
        /// </summary>
        [HttpPost("CreatePersonaJuridica")]
        public async Task<ActionResult> Create(CreatePersonaJudiricaRequest request)
        {
            var response = await new CreatePersonaJudiricaCommand(_unitOfWork).Handle(request);
            if (response.Status == 201)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

    }
}
