using ACME.Application.Shared;
using ACME.Domain.Entities;
using ACME.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Application.Movimientos.CuentaAhorros.Create
{
    public class CreateMovimientoCuentaAhorroCommand
    {
        private readonly IUnitOfWorkRepository _unitOfWork;
        public CreateMovimientoCuentaAhorroCommand(IUnitOfWorkRepository unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<MovimientoCuentaAhorro>> Handle(CreateMovimientoCuentaAhorroRequest request)
        {

            if (request.Monto <= 0)
            {
                return new Response<MovimientoCuentaAhorro>("monto no valido", 400);
            }
            await _unitOfWork.BeginTransaction();

            var updateCuentaAhorro = _unitOfWork.GenericRepository<CuentaAhorro>().FindFirstOrDefault(ca => ca.ID == request.CuentaAhorroID);

            if (updateCuentaAhorro is null)
            {
                return new Response<MovimientoCuentaAhorro>("No se encontro la cuenta", 400);
            }
            else
            {
                try
                {
                    if (request.TipoMovimiento.Equals("Retiro"))
                    {
                        if (ValidateSaldoDisponible(request))
                        {
                            var movimientoCreated = _unitOfWork.GenericRepository<MovimientoCuentaAhorro>().AddAndReturn(MapMovimientoCuentaAhorro(request));

                            updateCuentaAhorro.SaldoDisponible = updateCuentaAhorro.SaldoDisponible - request.Monto;

                            updateCuentaAhorro.SaldoTotal = updateCuentaAhorro.SaldoDisponible + updateCuentaAhorro.SaldoEnCanje;

                            _unitOfWork.GenericRepository<CuentaAhorro>().Update(updateCuentaAhorro);
                            await _unitOfWork.Commit();
                            return new Response<MovimientoCuentaAhorro>("Retiro exitoso", 201);

                        }
                        else
                        {
                            return new Response<MovimientoCuentaAhorro>("Error, no hay dinero sficiente para retirar", 400);
                        }

                    }
                    else if (request.TipoMovimiento.Equals("Deposito en Efectivo"))
                    {
                        var movimientoCreated = _unitOfWork.GenericRepository<MovimientoCuentaAhorro>().AddAndReturn(MapMovimientoCuentaAhorro(request));
                        updateCuentaAhorro.SaldoDisponible = updateCuentaAhorro.SaldoDisponible + request.Monto;

                        updateCuentaAhorro.SaldoTotal =  updateCuentaAhorro.SaldoDisponible + updateCuentaAhorro.SaldoEnCanje;

                        _unitOfWork.GenericRepository<CuentaAhorro>().Update(updateCuentaAhorro);
                        await _unitOfWork.Commit();
                        return new Response<MovimientoCuentaAhorro>("Movimiento exitoso", 201);

                    }
                    else if (request.TipoMovimiento.Equals("Deposito en Cheque"))
                    {
                        var movimientoCreated = _unitOfWork.GenericRepository<MovimientoCuentaAhorro>().AddAndReturn(MapMovimientoCuentaAhorro(request));
                        updateCuentaAhorro.SaldoEnCanje = updateCuentaAhorro.SaldoEnCanje +request.Monto;

                        updateCuentaAhorro.SaldoTotal = updateCuentaAhorro.SaldoDisponible + updateCuentaAhorro.SaldoEnCanje;

                        _unitOfWork.GenericRepository<CuentaAhorro>().Update(updateCuentaAhorro);
                        await _unitOfWork.Commit();
                        return new Response<MovimientoCuentaAhorro>("Movimiento exitoso su dinero esta en canje", 201);
                    }
                    else
                    {
                        return new Response<MovimientoCuentaAhorro>("Error en el tipo de movimiento", 400);
                    }
                }
                catch (Exception)
                {
                    await _unitOfWork.Rollback();
                    return new Response<MovimientoCuentaAhorro>($"Error", 500);
                }
            }
        }

        private bool ValidateSaldoDisponible(CreateMovimientoCuentaAhorroRequest request)
        {
            _unitOfWork.BeginTransaction();

            var cuentaAhorro = _unitOfWork.GenericRepository<CuentaAhorro>().FindBy(ca => ca.ID == request.CuentaAhorroID).FirstOrDefault();

            if (cuentaAhorro != null && cuentaAhorro.SaldoDisponible > request.Monto)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private MovimientoCuentaAhorro MapMovimientoCuentaAhorro(CreateMovimientoCuentaAhorroRequest request)
        {
            return new MovimientoCuentaAhorro
            {
                CuentaAhorroID = request.CuentaAhorroID,
                Monto = request.Monto,
                TipoMovimiento = request.TipoMovimiento,
            };

        }

    }
}
