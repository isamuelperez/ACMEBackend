using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Application.Movimientos.CuentaAhorros.Create
{
    public class CreateMovimientoCuentaAhorroRequest
    {
        public int CuentaAhorroID { get; set; }
        public decimal Monto { get; set; }
        public string? TipoMovimiento { get; set; }  // Depósitos en Efectivo (+), Depósitos en Cheques (+) y Retiro (-) / Una vez el banco confirma el cheque, el saldo en canje pasa a saldo disponible.
    }
}
