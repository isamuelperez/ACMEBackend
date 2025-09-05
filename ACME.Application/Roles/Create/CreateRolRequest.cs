using ACME.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Application.Roles.Create
{
    public class CreateRolRequest
    {
        public string ? Nombre { get; set; }
    }

    public class CreateRolAssingRequest
    {
        public int PersonaID { get; set; }
        public int RolID { get; set; }

    }
}
