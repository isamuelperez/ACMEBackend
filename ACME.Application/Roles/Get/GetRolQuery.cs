using ACME.Application.Shared;
using ACME.Domain.Entities;
using ACME.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Application.Roles.Get
{
    public class GetRolQuery
    {
        private readonly IUnitOfWorkRepository _unitOfWork;
        public GetRolQuery(IUnitOfWorkRepository unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<List<GetRolResponse>>> Handle()
        {
            await _unitOfWork.BeginTransaction();

            var roles = _unitOfWork.GenericRepository<Rol>().GetAll().ToList();
            return new Response<List<GetRolResponse>>("Roles encontrados", 200, MapRoles(roles));

        }


        private List<GetRolResponse> MapRoles(List<Rol> roles)
        {
            List<GetRolResponse> getRolResponses = new List<GetRolResponse>();

            foreach (var rol in roles) {

                getRolResponses.Add(new GetRolResponse { ID=rol.ID, Nombre = rol.Nombre });
            }

            return getRolResponses;
        }
    }
}
