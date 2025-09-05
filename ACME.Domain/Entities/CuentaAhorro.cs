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
    public class CuentaAhorro
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        [Required]
        public string ? NumeroCuenta { get; set; }
        [Precision(18, 2)]
        public decimal SaldoTotal { get; set; }
        [Precision(18, 2)]
        public decimal SaldoEnCanje { get; set; }
        [Precision(18, 2)]
        public decimal SaldoDisponible { get; set; }
        public string ? EstadoCuenta { get; set; }
        public ICollection<MovimientoCuentaAhorro> ? Movimientos { get; set; }
        public ICollection<CuentaAhorroTitular> ? Titulares { get; set; }
    }
}
