using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Application.Personas.Create.Natural
{
    public class CreatePersonaNaturalRequest
    {
        public string? TipoDocumento { get; set; }
        public string? NumeroDocumento { get; set; }
        public string? Nombres { get; set; }
        public string? Apellidos { get; set; }
        public string? DepartamentoResidencia { get; set; }
        public string? MunicipioResidencia { get; set; }
    }
}
