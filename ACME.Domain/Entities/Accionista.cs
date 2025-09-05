using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Domain.Entities
{
    public class Accionista
    {
        public int PersonaJuridicaID { get; set; }
        public PersonaJuridica ? PersonaJuridica { get; set; }
        public int AccionistaID { get; set; }
        public Persona ? Persona { get; set; }
    }
}
