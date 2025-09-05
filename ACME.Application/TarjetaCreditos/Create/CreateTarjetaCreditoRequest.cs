using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Application.TarjetaCreditos.Create
{
    public class CreateTarjetaCreditoRequest
    {
        public string? Franquicia { get; set; }
        public decimal CupoAprobado { get; set; }
        public decimal CupoDisponible { get; set; }
        public string? EstadoTarjeta { get; set; }
        public int TitularID { get; set; }
    }
}
