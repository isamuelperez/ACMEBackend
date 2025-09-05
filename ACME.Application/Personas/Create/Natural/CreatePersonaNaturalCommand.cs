using ACME.Application.Personas.Create.Judirica;
using ACME.Application.Shared;
using ACME.Domain.Entities;
using ACME.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Application.Personas.Create.Natural
{
    public class CreatePersonaNaturalCommand
    {
        private readonly IUnitOfWorkRepository _unitOfWork;
        public CreatePersonaNaturalCommand(IUnitOfWorkRepository unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<PersonaNatural>> Handle(CreatePersonaNaturalRequest request)
        {
            await _unitOfWork.BeginTransaction();

            if (request is null) return new Response<PersonaNatural>("La persona es nula", 400);

            else
            {
                try
                {
                    var persona = _unitOfWork.GenericRepository<PersonaNatural>().
                        FindBy(p => p.NumeroDocumento == request.NumeroDocumento)?.FirstOrDefault();
                    if (persona is null)
                    {
                        var personaeCreate = _unitOfWork.GenericRepository<PersonaNatural>().AddAndReturn(MapPersona(request));
                        await _unitOfWork.Commit();
                        return new Response<PersonaNatural>($"Se creo registro la persona: {personaeCreate.Nombres} {personaeCreate.Apellidos}", personaeCreate);
                    }

                    return new Response<PersonaNatural>($"Persona con docmuento #: {request.NumeroDocumento} ya existe", 400);
                }
                catch (Exception)
                {
                    await _unitOfWork.Rollback();
                    return new Response<PersonaNatural>($"Error", 500);
                }
            }
        }

        private PersonaNatural MapPersona(CreatePersonaNaturalRequest request)
        {

            return new PersonaNatural
            {
                TipoDocumento = request.TipoDocumento,
                NumeroDocumento = request.NumeroDocumento,
                Nombres = request.Nombres,
                Apellidos = request.Apellidos,
                DepartamentoResidencia = request.DepartamentoResidencia,
                MunicipioResidencia = request.MunicipioResidencia,
            };

        }
    }
}
