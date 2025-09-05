using ACME.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Application.CuentaAhorros.Create
{
    public class CreateCuentaAhorroRequest
    { 
        public decimal SaldoTotal { get; set; }
        public decimal SaldoEnCanje { get; set; }
        public decimal SaldoDisponible { get; set; }
        public string ? EstadoCuenta { get; set; }
    }

    public class CreateCuentaAhorroAssingRequest
    {
        public int CuentaAhorroID { get; set; }
        public int PersonaID { get; set; }
    }
}
