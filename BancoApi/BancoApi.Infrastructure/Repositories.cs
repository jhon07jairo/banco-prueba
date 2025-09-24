using BancoApi.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoApi.Infrastructure
{
	public class ClientesRepository : IClientesRepository
	{
		private readonly AppDbContext _db;
		public ClientesRepository(AppDbContext db) => _db = db;

		public Task<Cliente?> GetAsync(Guid id) => _db.Clientes.FindAsync(id).AsTask();
		public async Task AddAsync(Cliente e) { _db.Clientes.Add(e); await _db.SaveChangesAsync(); }
		public async Task UpdateAsync(Cliente e) { _db.Clientes.Update(e); await _db.SaveChangesAsync(); }
		public async Task DeleteAsync(Guid id)
		{
			var e = await GetAsync(id); if (e is null) return;
			_db.Clientes.Remove(e); await _db.SaveChangesAsync();
		}

		public Task<Cliente?> GetByClienteIdAsync(string clienteId) =>
			_db.Clientes.Include(c => c.Cuentas).FirstOrDefaultAsync(c => c.ClienteId == clienteId);

		public Task<bool> ExistsByIdentificacionAsync(string identificacion) =>
			_db.Clientes.AnyAsync(c => c.Identificacion == identificacion);

		public async Task<IEnumerable<Cliente>> GetAllAsync()
		{
			return await _db.Clientes.AsNoTracking().ToListAsync();
		}

		public async Task<Cliente?> GetByIdAsync(Guid id)
			=> await _db.Clientes.FindAsync(id);

		public async Task DeleteAsync(Cliente cliente)
		{
			_db.Clientes.Remove(cliente);
			await _db.SaveChangesAsync();
		}

	}

	public class CuentasRepository : ICuentasRepository
	{
		private readonly AppDbContext _db;
		public CuentasRepository(AppDbContext db) => _db = db;

		public Task<Cuenta?> GetAsync(Guid id) => _db.Cuentas.FindAsync(id).AsTask();
		public async Task AddAsync(Cuenta e) { _db.Cuentas.Add(e); await _db.SaveChangesAsync(); }
		public async Task UpdateAsync(Cuenta e) { _db.Cuentas.Update(e); await _db.SaveChangesAsync(); }
		public async Task DeleteAsync(Guid id) { var e = await GetAsync(id); if (e != null) { _db.Cuentas.Remove(e); await _db.SaveChangesAsync(); } }

		public Task<Cuenta?> GetByNumeroAsync(string n, bool withMovs = false)
			=> withMovs ? _db.Cuentas.Include(c => c.Movimientos).FirstOrDefaultAsync(c => c.NumeroCuenta == n)
						: _db.Cuentas.FirstOrDefaultAsync(c => c.NumeroCuenta == n);

		public Task<List<Cuenta>> GetByClienteAsync(Guid clienteId)
			=> _db.Cuentas.Where(c => c.ClienteIdFk == clienteId).ToListAsync();

		public async Task<IEnumerable<Cuenta>> GetAllAsync(bool withCliente = false)
		{
			IQueryable<Cuenta> q = _db.Cuentas.AsQueryable();
			if (withCliente)
				q = q.Include(c => c.Cliente); // para poder leer c.Cliente.ClienteId

			return await q.AsNoTracking().ToListAsync();
		}

		public async Task<Cuenta?> GetByIdAsync(Guid id)
		=> await _db.Cuentas.FindAsync(id);

		//public async Task UpdateAsync(Cuenta cuenta)
		//{
		//	_db.Cuentas.Update(cuenta);
		//	await _db.SaveChangesAsync();
		//}

		public async Task DeleteAsync(Cuenta cuenta)
		{
			_db.Cuentas.Remove(cuenta);
			await _db.SaveChangesAsync();
		}
	}

	public class MovimientosRepository : IMovimientosRepository
	{
		private readonly AppDbContext _db;
		public MovimientosRepository(AppDbContext db) => _db = db;

		public Task<Movimiento?> GetAsync(Guid id) => _db.Movimientos.FindAsync(id).AsTask();
		public async Task AddAsync(Movimiento e) { _db.Movimientos.Add(e); await _db.SaveChangesAsync(); }
		public async Task UpdateAsync(Movimiento e) { _db.Movimientos.Update(e); await _db.SaveChangesAsync(); }
		public async Task DeleteAsync(Guid id) { var e = await GetAsync(id); if (e != null) { _db.Movimientos.Remove(e); await _db.SaveChangesAsync(); } }

		public Task<List<Movimiento>> GetByCuentaAndDateRangeAsync(Guid cuentaId, DateTime f, DateTime t)
			=> _db.Movimientos.Where(m => m.CuentaIdFk == cuentaId && m.Fecha >= f && m.Fecha <= t)
							  .OrderByDescending(m => m.Fecha).ToListAsync();

		public Task<decimal> TotalDebitosHoyAsync(Guid cuentaId, DateTime hoyUtc)
			=> _db.Movimientos.Where(m => m.CuentaIdFk == cuentaId
									  && m.Valor < 0
									  && m.Fecha.Date == hoyUtc.Date)
							  .SumAsync(m => -m.Valor);

		public async Task<List<Movimiento>> GetAllAsync(bool withCuenta = false)
		{
			IQueryable<Movimiento> q = _db.Movimientos;
			if (withCuenta) q = q.Include(m => m.Cuenta);
			return await q.AsNoTracking()
						  .OrderByDescending(m => m.Fecha)
						  .ToListAsync();
		}

		public async Task<List<Movimiento>> GetByNumeroCuentaAsync(string numeroCuenta)
		{
			return await _db.Movimientos
				.Include(m => m.Cuenta)
				.Where(m => m.Cuenta!.NumeroCuenta == numeroCuenta)
				.OrderByDescending(m => m.Fecha)
				.AsNoTracking()
				.ToListAsync();
		}
	}
}

