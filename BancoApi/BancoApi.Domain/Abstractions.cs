using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoApi.Domain
{
	public interface IRepository<T> where T : BaseEntity
	{
		Task<T?> GetAsync(Guid id);
		Task AddAsync(T entity);
		Task UpdateAsync(T entity);
		Task DeleteAsync(Guid id);
	}

	public interface IClientesRepository : IRepository<Cliente>
	{
		Task<Cliente?> GetByClienteIdAsync(string clienteId);
		Task<bool> ExistsByIdentificacionAsync(string identificacion);
		Task<IEnumerable<Cliente>> GetAllAsync();
		Task<Cliente?> GetByIdAsync(Guid id);
		Task UpdateAsync(Cliente e);
		Task DeleteAsync(Cliente cliente);

	}

	public interface ICuentasRepository : IRepository<Cuenta>
	{
		Task<Cuenta?> GetByNumeroAsync(string numeroCuenta, bool withMovs = false);
		Task<List<Cuenta>> GetByClienteAsync(Guid clienteId);
		Task<IEnumerable<Cuenta>> GetAllAsync(bool withCliente = false);

		Task<Cuenta?> GetByIdAsync(Guid id);
		Task UpdateAsync(Cuenta cuenta);
		Task DeleteAsync(Cuenta cuenta);
	}

	public interface IMovimientosRepository : IRepository<Movimiento>
	{
		Task<List<Movimiento>> GetByCuentaAndDateRangeAsync(Guid cuentaId, DateTime fromUtc, DateTime toUtc);
		Task<decimal> TotalDebitosHoyAsync(Guid cuentaId, DateTime hoyUtc);
		Task<List<Movimiento>> GetAllAsync(bool withCuenta = false);
		Task<List<Movimiento>> GetByNumeroCuentaAsync(string numeroCuenta);
	}

}
