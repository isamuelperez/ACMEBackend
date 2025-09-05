using ACME.Application.Movimientos.CuentaAhorros.Create;
using ACME.Application.Movimientos.tarjetasCredito.Create;
using ACME.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ACMEAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class MovimientoController : ControllerBase
    {
        private readonly IUnitOfWorkRepository _unitOfWork;
        public MovimientoController(IUnitOfWorkRepository unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// TipoMovimiento: Retiro - Deposito en Efectivo - Deposito en Cheque
        /// </summary>

        [HttpPost("CuentaAhorro")]
        public async Task<ActionResult> Create(CreateMovimientoCuentaAhorroRequest request)
        {
            var response = await new CreateMovimientoCuentaAhorroCommand(_unitOfWork).Handle(request);
            if (response.Status == 201)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

        /// <summary>
        /// TipoMovimiento: Avance - Compras Nacionales - Pago de Tarjeta
        /// </summary>
        [HttpPost("TarjetaCredito")]
        public async Task<ActionResult> Create(CreateMovimientoTarjetaCreditoRequest request)
        {
            var response = await new CreateMovimientoTarjetaCreditoCommand(_unitOfWork).Handle(request);
            if (response.Status == 201)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }
    }
}
