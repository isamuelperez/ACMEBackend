using ACME.Application.CuentaAhorros.Create;
using ACME.Application.Shared;
using ACME.Domain.Entities;
using ACME.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Application.TarjetaCreditos.Create
{
    public class CreateTarjetaCreditoCommand
    {
        private readonly IUnitOfWorkRepository _unitOfWork;
        public CreateTarjetaCreditoCommand(IUnitOfWorkRepository unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<TarjetaCredito>> Handle(CreateTarjetaCreditoRequest request)
        {
            await _unitOfWork.BeginTransaction();

            var persona = _unitOfWork.GenericRepository<Persona>().FindFirstOrDefault(p=> p.ID == request.TitularID);

            if (persona is null) return new Response<TarjetaCredito>("La persona no existe", 400);

            else
            {
                try
                {
                    var tarjetaCreated = _unitOfWork.GenericRepository<TarjetaCredito>().AddAndReturn(MapTarjetaCredito(request));
                    await _unitOfWork.Commit();
                    return new Response<TarjetaCredito>($"Se registro la tarjeta de credito #: {tarjetaCreated.NumeroTarjeta}", tarjetaCreated);

                }
                catch (Exception)
                {
                    await _unitOfWork.Rollback();
                    return new Response<TarjetaCredito>($"Error", 500);
                }
            }
        }

        private TarjetaCredito MapTarjetaCredito(CreateTarjetaCreditoRequest request)
        {

            return new TarjetaCredito
            {
                NumeroTarjeta = GeneraNumeroTarjeta(),
                CupoAprobado = request.CupoAprobado,
                CupoDisponible = request.CupoDisponible,
                EstadoTarjeta = request.EstadoTarjeta,
                Franquicia = request.Franquicia,
                TotalPagar = 0,
                TitularID = request.TitularID,
            };

        }

        public static string GeneraNumeroTarjeta()
        {
            string timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            string random = new Random().Next(10, 99).ToString();
            return timestamp + random;
        }
    }
}
