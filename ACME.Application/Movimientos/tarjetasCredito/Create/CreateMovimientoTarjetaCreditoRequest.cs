using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Application.Movimientos.tarjetasCredito.Create
{
    public class CreateMovimientoTarjetaCreditoRequest
    {
        public int TarjetaCreditoID { get; set; }
        public decimal Monto { get; set; }
        public string? TipoMovimiento { get; set; } //  Compras Nacionales (-), Cuota de Manejo(-), Pago de Tarjeta(+) y Retiros por Avance(-), 

    }
}
