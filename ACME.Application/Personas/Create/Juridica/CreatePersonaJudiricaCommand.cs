using ACME.Application.Shared;
using ACME.Domain.Entities;
using ACME.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ACME.Application.Personas.Create.Judirica
{
    public class CreatePersonaJudiricaCommand
    {
        private readonly IUnitOfWorkRepository _unitOfWork;
        public CreatePersonaJudiricaCommand(IUnitOfWorkRepository unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<PersonaJuridica>> Handle(CreatePersonaJudiricaRequest request)
        {
            await _unitOfWork.BeginTransaction();
            
            if (request is null) return new Response<PersonaJuridica>("La Persona es nula", 400);

            else
            {
                try
                {
                    var persona = _unitOfWork.GenericRepository<PersonaJuridica>().
                        FindBy(p => p.NIT == request.NIT)?.FirstOrDefault();
                    if (persona is null)
                    {
                        var personaeCreate = _unitOfWork.GenericRepository<PersonaJuridica>().AddAndReturn(MapPersona(request));
                        await _unitOfWork.Commit();
                        return new Response<PersonaJuridica>($"Se registro la persona: {personaeCreate.RazonSocial}", personaeCreate);
                    }

                    return new Response<PersonaJuridica>($"Persona con NIT #: {request.NIT} ya existe", 400);
                }
                catch (Exception)
                {
                    await _unitOfWork.Rollback();
                    return new Response<PersonaJuridica>($"Error", 500);
                }
            }
        }

        private PersonaJuridica MapPersona(CreatePersonaJudiricaRequest request)
        {

            return new PersonaJuridica
            {
                TipoDocumento = "NIT",
                NIT = request.NIT,
                RazonSocial = request.RazonSocial,
                TipoEmpresa = request.TipoEmpresa,
                RepresentanteLegalID = request.RepresentanteLegalID,
            };

        }

    }
}
