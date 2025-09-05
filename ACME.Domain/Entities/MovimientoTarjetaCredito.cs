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
    public class MovimientoTarjetaCredito
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        public int TarjetaCreditoID { get; set; }
        public TarjetaCredito ? TarjetaCredito { get; set; }
        [Precision(18, 2)]
        public decimal Monto { get; set; }
        public string ? TipoMovimiento { get; set; }
        public DateTime FechaTransaccion { get; set; } = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        public string ? NumeroTransaccionUnico { get; set; } = DateTime.Now.ToString("yyyyMMddHHmmssfff");
    }
}
