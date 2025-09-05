using ACME.Application.Shared;
using ACME.Domain.Entities;
using ACME.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Application.Movimientos.tarjetasCredito.Create
{
    public class CreateMovimientoTarjetaCreditoCommand
    {
        private readonly IUnitOfWorkRepository _unitOfWork;
        public CreateMovimientoTarjetaCreditoCommand(IUnitOfWorkRepository unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<MovimientoTarjetaCredito>> Handle(CreateMovimientoTarjetaCreditoRequest request)
        {
            if (request.Monto <= 0)
            {
                return new Response<MovimientoTarjetaCredito>("monto no valido", 400);
            }
            await _unitOfWork.BeginTransaction();

            var updateTarjeta = _unitOfWork.GenericRepository<TarjetaCredito>().FindBy(t => t.ID == request.TarjetaCreditoID).FirstOrDefault();

            if (updateTarjeta is null)
            {
                return new Response<MovimientoTarjetaCredito>("No se encontro la tarjeta", 400);
            }
            else
            {
                try
                {
                    if (request.TipoMovimiento.Equals("Avance") || request.TipoMovimiento.Equals("Compras Nacionales") || request.TipoMovimiento.Equals("Cuota de Manejo"))
                    {
                        if (ValidateSaldoDisponible(request))
                        {
                            var movimientoCreated = _unitOfWork.GenericRepository<MovimientoTarjetaCredito>().AddAndReturn(MapMovimientoTarjetaCreditto(request));
                            updateTarjeta.TotalPagar = request.Monto;
                            updateTarjeta.CupoDisponible = updateTarjeta.CupoDisponible - request.Monto;

                            _unitOfWork.GenericRepository<TarjetaCredito>().Update(updateTarjeta);
                            await _unitOfWork.Commit();
                            return new Response<MovimientoTarjetaCredito>("Movimeinto exitoso", 201);

                        }
                        else
                        {
                            return new Response<MovimientoTarjetaCredito>("Error, no hay dinero sficiente para retirar", 400);
                        }

                    }
                    else if (request.TipoMovimiento.Equals("Pago de Tarjeta"))
                    {
                        var movimientoCreated = _unitOfWork.GenericRepository<MovimientoTarjetaCredito>().AddAndReturn(MapMovimientoTarjetaCreditto(request));
                        updateTarjeta.TotalPagar = updateTarjeta.CupoDisponible - request.Monto;
                        updateTarjeta.CupoDisponible = updateTarjeta.CupoDisponible + request.Monto;

                        _unitOfWork.GenericRepository<TarjetaCredito>().Update(updateTarjeta);
                        await _unitOfWork.Commit();
                        return new Response<MovimientoTarjetaCredito>("Movimiento exitoso", 201);

                    }
                    else
                    {
                        return new Response<MovimientoTarjetaCredito>("Error en el tipo de movimiento", 400);
                    }
                }
                catch (Exception)
                {
                    await _unitOfWork.Rollback();
                    return new Response<MovimientoTarjetaCredito>($"Error", 500);
                }
            }
        }


        private bool ValidateSaldoDisponible(CreateMovimientoTarjetaCreditoRequest request)
        {
            _unitOfWork.BeginTransaction();

            var cuentaAhorro = _unitOfWork.GenericRepository<TarjetaCredito>().FindFirstOrDefault(ca => ca.ID == request.TarjetaCreditoID);

            if (cuentaAhorro != null && cuentaAhorro.CupoDisponible > request.Monto)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private MovimientoTarjetaCredito MapMovimientoTarjetaCreditto(CreateMovimientoTarjetaCreditoRequest request)
        {
            return new MovimientoTarjetaCredito
            {
                TarjetaCreditoID = request.TarjetaCreditoID,
                Monto = request.Monto,
                TipoMovimiento = request.TipoMovimiento,
            };

        }

    }
}
