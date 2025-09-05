using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Domain.Entities
{
    public class CuentaAhorroTitular
    {
        public int CuentaAhorroID { get; set; }
        public CuentaAhorro ? CuentaAhorro { get; set; }
        public int PersonaID { get; set; }
        public Persona ? Persona { get; set; }
    }
}
