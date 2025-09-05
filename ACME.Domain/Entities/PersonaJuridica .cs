using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Domain.Entities
{
    public class PersonaJuridica : Persona
    {
        public string ? NIT { get; set; }
        public string ? RazonSocial { get; set; }
        public string ? TipoEmpresa { get; set; }
        public int RepresentanteLegalID { get; set; }
        public Persona ? RepresentanteLegal { get; set; }
        public ICollection<Accionista> ? Accionistas { get; set; }
    }
}
