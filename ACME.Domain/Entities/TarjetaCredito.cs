using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Domain.Entities
{
    public class TarjetaCredito
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        public string ? Franquicia { get; set; }
        public string ? NumeroTarjeta { get; set; }
        [Precision(18, 2)]
        public decimal CupoAprobado { get; set; }
        [Precision(18, 2)]
        public decimal CupoDisponible { get; set; }
        [Precision(18, 2)]
        public decimal TotalPagar { get; set; }
        public string ? EstadoTarjeta { get; set; }
        public int TitularID { get; set; }
        public Persona ? Titular { get; set; }
        public ICollection<MovimientoTarjetaCredito> ? Movimientos { get; set; }
    }
}
