using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Domain.Entities
{
    public class PersonaRol
    {
        public int PersonaID { get; set; }
        public Persona ? Persona { get; set; }
        public int RolID { get; set; }
        public Rol ? Rol { get; set; }
    }
}
