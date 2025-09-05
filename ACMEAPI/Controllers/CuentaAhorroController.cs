using ACME.Application.CuentaAhorros.Create;
using ACME.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ACMEAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CuentaAhorroController : ControllerBase
    {
        private readonly IUnitOfWorkRepository _unitOfWork;
        public CuentaAhorroController(IUnitOfWorkRepository unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        /// <summary>
        /// EstadoCuenta: ACTIVA - INACTIVA
        /// </summary>
        [HttpPost("Create")]
        public async Task<ActionResult> Create(CreateCuentaAhorroRequest request)
        {
            var response = await new CreateCuentaAhorroCommand(_unitOfWork).Handle(request);
            if (response.Status == 201)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

        [HttpPost("Assing")]
        public async Task<ActionResult> Assing(CreateCuentaAhorroAssingRequest request)
        {
            var response = await new CreateCuentaAhorroCommand(_unitOfWork).Handle(request);
            if (response.Status == 201)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }
    }
}
