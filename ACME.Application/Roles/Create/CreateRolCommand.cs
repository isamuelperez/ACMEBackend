using ACME.Application.Shared;
using ACME.Domain.Entities;
using ACME.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Application.Roles.Create
{
    public class CreateRolCommand
    {
        private readonly IUnitOfWorkRepository _unitOfWork;
        public CreateRolCommand(IUnitOfWorkRepository unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Response<Rol>> Handle(CreateRolRequest request)
        {
            await _unitOfWork.BeginTransaction();

            if (request is null) return new Response<Rol>("La Persona es nula", 400);

            else
            {
                try
                {
                    var persona = _unitOfWork.GenericRepository<Rol>().
                        FindBy(p => p.Nombre == request.Nombre)?.FirstOrDefault();

                    if (persona is null)
                    {
                        var rolCreate = _unitOfWork.GenericRepository<Rol>().AddAndReturn(new Rol { Nombre = request.Nombre });
                        await _unitOfWork.Commit();
                        return new Response<Rol>($"Se registro el rol: {rolCreate.Nombre}", rolCreate);
                    }

                    return new Response<Rol>($"Rol {request.Nombre} ya existe", 400);
                }
                catch (Exception)
                {
                    await _unitOfWork.Rollback();
                    return new Response<Rol>($"Error", 500);
                }
            }
        }

        public async Task<Response<PersonaRol>> Handle(CreateRolAssingRequest request)
        {
            await _unitOfWork.BeginTransaction();

            if (request is null) return new Response<PersonaRol>("el rol es nulo", 400);

            else
            {
                try
                {
                    var rolAssing = _unitOfWork.GenericRepository<PersonaRol>()
                          .AddAndReturn(new PersonaRol { PersonaID = request.PersonaID, RolID = request.RolID });
                    await _unitOfWork.Commit();
                    return new Response<PersonaRol>($"Se asigno el rol: {rolAssing.RolID} correctamente", rolAssing);
                }
                catch (Exception)
                {
                    await _unitOfWork.Rollback();
                    return new Response<PersonaRol>($"Error", 500);
                }
            }
        }
    }
}
