using ACME.Application.Personas.Create.Natural;
using ACME.Application.TarjetaCreditos.Create;
using ACME.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ACMEAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TarjetaCreditoController : ControllerBase
    {
        private readonly IUnitOfWorkRepository _unitOfWork;
        public TarjetaCreditoController(IUnitOfWorkRepository unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost("CreateTarjetaCredito")]
        public async Task<ActionResult> Create(CreateTarjetaCreditoRequest request)
        {
            var response = await new CreateTarjetaCreditoCommand(_unitOfWork).Handle(request);
            if (response.Status == 201)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }
    }
}
