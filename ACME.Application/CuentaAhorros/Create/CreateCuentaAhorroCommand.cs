using ACME.Application.Personas.Create.Judirica;
using ACME.Application.Shared;
using ACME.Domain.Entities;
using ACME.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Application.CuentaAhorros.Create
{
    public class CreateCuentaAhorroCommand
    {
        private readonly IUnitOfWorkRepository _unitOfWork;
        public CreateCuentaAhorroCommand(IUnitOfWorkRepository unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<CuentaAhorro>> Handle(CreateCuentaAhorroRequest request)
        {
            await _unitOfWork.BeginTransaction();

            if (request is null) return new Response<CuentaAhorro>("La cuenta es nula", 400);

            else
            {
                try
                {
                    var cuentaCreated = _unitOfWork.GenericRepository<CuentaAhorro>().AddAndReturn(MapCuentaAhorro(request));
                    await _unitOfWork.Commit();
                    return new Response<CuentaAhorro>($"Se registro la cuenta #: {cuentaCreated.NumeroCuenta}", cuentaCreated);

                }
                catch (Exception)
                {
                    await _unitOfWork.Rollback();
                    return new Response<CuentaAhorro>($"Error", 500);
                }
            }
        }

        private CuentaAhorro MapCuentaAhorro(CreateCuentaAhorroRequest request)
        {

            return new CuentaAhorro
            {
                NumeroCuenta = GenerarNumeroCuenta(),
                SaldoTotal = request.SaldoTotal,
                SaldoDisponible = request.SaldoDisponible,
                SaldoEnCanje = request.SaldoEnCanje,
                EstadoCuenta = request.EstadoCuenta,
            };

        }

        private  string GenerarNumeroCuenta()
        {
            string timestamp = DateTime.UtcNow.ToString("yyMMddHHmm");
            string random = new Random().Next(10, 99).ToString();
            return timestamp + random;
        }
    }
}
