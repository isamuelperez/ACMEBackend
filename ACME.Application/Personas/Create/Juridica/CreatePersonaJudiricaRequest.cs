using ACME.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Application.Personas.Create.Judirica
{
    public class CreatePersonaJudiricaRequest
    {
        public string? NIT { get; set; }
        public string? RazonSocial { get; set; }
        public string? TipoEmpresa { get; set; }
        public int RepresentanteLegalID { get; set; }
    }
}
