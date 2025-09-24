using BancoApi.Application;
using BancoApi.Domain;
using BancoApi.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoApi.Application
{
	public interface IBankingService
	{
		Task<ClienteDto> CrearClienteAsync(ClienteCreateDto dto);
		Task<IEnumerable<ClienteDto>> GetAllClientesAsync();
		Task<ClienteDto> ActualizarClienteAsync(Guid id, ClienteUpdateDto dto);
		Task EliminarClienteAsync(Guid id);
		Task<CuentaDto> CrearCuentaAsync(CuentaCreateDto dto);
		Task<IEnumerable<CuentaDto>> GetAllCuentasAsync();
		Task<CuentaDto> ActualizarCuentaAsync(Guid id, CuentaUpdateDto dto);
		Task EliminarCuentaAsync(Guid id);
		Task<MovimientoDto> RegistrarMovimientoAsync(MovimientoCreateDto dto);
		Task<IEnumerable<MovimientoDto>> GetMovimientosAsync(string? numeroCuenta = null);

		Task<ReporteDto> GenerarReporteAsync(ReporteFiltroDto filtro);
		Task<byte[]> GenerarReportePdfAsync(ReporteFiltroDto filtro);
	

	}

	public class BusinessException : Exception
	{
		public BusinessException(string message) : base(message) { }
	}

	public class BankingService : IBankingService
	{
		private readonly IClientesRepository _clientes;
		private readonly ICuentasRepository _cuentas;
		private readonly IMovimientosRepository _movs;
		private const decimal LIMITE_DIARIO_RETIRO = 1000m;

		public BankingService(IClientesRepository cl, ICuentasRepository cu, IMovimientosRepository mo)
		{
			_clientes = cl;
			_cuentas = cu;
			_movs = mo;
		}

		public async Task<ClienteDto> CrearClienteAsync(ClienteCreateDto dto)
		{
			if (await _clientes.ExistsByIdentificacionAsync(dto.Persona.Identificacion))
				throw new BusinessException("Identificación ya registrada.");

			var cli = new Cliente
			{
				ClienteId = dto.ClienteId,
				ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(dto.Contrasena),
				Estado = true,
				Nombre = dto.Persona.Nombre,
				Genero = dto.Persona.Genero,
				Edad = dto.Persona.Edad,
				Identificacion = dto.Persona.Identificacion,
				Direccion = dto.Persona.Direccion,
				Telefono = dto.Persona.Telefono
			};

			await _clientes.AddAsync(cli);

			return new ClienteDto(
				cli.Id,
				cli.ClienteId,
				cli.Estado,
				new PersonaDto(cli.Nombre, cli.Genero, cli.Edad, cli.Identificacion, cli.Direccion, cli.Telefono)
			);
		}

		public async Task<IEnumerable<ClienteDto>> GetAllClientesAsync()
		{
			var clientes = await _clientes.GetAllAsync();
			return clientes.Select(c => new ClienteDto(
				c.Id,
				c.ClienteId,
				c.Estado,
				new PersonaDto(
					c.Nombre,
					c.Genero,
					c.Edad,
					c.Identificacion,
					c.Direccion,
					c.Telefono
				)
			));
		}


		public async Task<ClienteDto> ActualizarClienteAsync(Guid id, ClienteUpdateDto dto)
		{
			var cli = await _clientes.GetByIdAsync(id)
					  ?? throw new BusinessException("Cliente no encontrado.");

			cli.Nombre = dto.Persona.Nombre;
			cli.Genero = dto.Persona.Genero;
			cli.Edad = dto.Persona.Edad;
			cli.Identificacion = dto.Persona.Identificacion;
			cli.Direccion = dto.Persona.Direccion;
			cli.Telefono = dto.Persona.Telefono;
			cli.Estado = dto.Estado;

			await _clientes.UpdateAsync(cli);

			return new ClienteDto(cli.Id, cli.ClienteId, cli.Estado,
				new PersonaDto(cli.Nombre, cli.Genero, cli.Edad, cli.Identificacion, cli.Direccion, cli.Telefono));
		}

		public async Task EliminarClienteAsync(Guid id)
		{
			var cli = await _clientes.GetByIdAsync(id)
					  ?? throw new BusinessException("Cliente no encontrado.");

			await _clientes.DeleteAsync(cli);
		}


		public async Task<CuentaDto> CrearCuentaAsync(CuentaCreateDto dto)
		{
			var cli = await _clientes.GetByClienteIdAsync(dto.ClienteId)
					  ?? throw new BusinessException("Cliente no encontrado.");

			var cuenta = new Cuenta
			{
				NumeroCuenta = dto.NumeroCuenta,
				Tipo = dto.Tipo,
				SaldoInicial = dto.SaldoInicial,
				Estado = dto.Estado,
				ClienteIdFk = cli.Id
			};

			await _cuentas.AddAsync(cuenta);

			return new CuentaDto(
				cuenta.Id,
				cuenta.NumeroCuenta,
				cuenta.Tipo,
				cuenta.SaldoInicial,
				cuenta.Estado,
				dto.ClienteId
			);
		}

		public async Task<IEnumerable<CuentaDto>> GetAllCuentasAsync()
		{
			// Pedimos al repo que traiga la relación con Cliente para poder tomar ClienteId (string)
			var cuentas = await _cuentas.GetAllAsync(withCliente: true);

			return cuentas.Select(c => new CuentaDto(
				c.Id,
				c.NumeroCuenta,
				c.Tipo,
				c.SaldoInicial,
				c.Estado,
				c.Cliente?.ClienteId ?? string.Empty
			));
		}

		public async Task<CuentaDto> ActualizarCuentaAsync(Guid id, CuentaUpdateDto dto)
		{
			var cuenta = await _cuentas.GetByIdAsync(id)
						 ?? throw new BusinessException("Cuenta no encontrada.");

			cuenta.Tipo = dto.Tipo;
			cuenta.SaldoInicial = dto.SaldoInicial;
			cuenta.Estado = dto.Estado;

			await _cuentas.UpdateAsync(cuenta);

			return new CuentaDto(cuenta.Id, cuenta.NumeroCuenta, cuenta.Tipo, cuenta.SaldoInicial, cuenta.Estado, cuenta.ClienteIdFk.ToString());
		}

		public async Task EliminarCuentaAsync(Guid id)
		{
			var cuenta = await _cuentas.GetByIdAsync(id)
						 ?? throw new BusinessException("Cuenta no encontrada.");

			await _cuentas.DeleteAsync(cuenta);
		}

		public async Task<MovimientoDto> RegistrarMovimientoAsync(MovimientoCreateDto dto)
		{
			var cta = await _cuentas.GetByNumeroAsync(dto.NumeroCuenta, withMovs: true)
					  ?? throw new BusinessException("Cuenta no encontrada.");

			if (!cta.Estado) throw new BusinessException("Cuenta inactiva.");

			var saldoActual = cta.Movimientos
				.OrderBy(m => m.Fecha)
				.LastOrDefault()?.SaldoDisponible ?? cta.SaldoInicial;

			// 👇 Normalizar tipo y valor
			var tipo = dto.TipoMovimiento?.Trim().ToLowerInvariant();
			decimal valor = (tipo == "debito" || tipo == "retiro")
				? -Math.Abs(dto.Valor)
				: Math.Abs(dto.Valor);

			// Validación saldo insuficiente
			if (valor < 0 && saldoActual + valor < 0)
				throw new BusinessException("Saldo no disponible");

			// Validación límite diario
			if (valor < 0)
			{
				var debitosHoy = await _movs.TotalDebitosHoyAsync(cta.Id, DateTime.UtcNow);
				var nuevoAcum = debitosHoy + Math.Abs(valor);
				if (nuevoAcum > LIMITE_DIARIO_RETIRO)
					throw new BusinessException("Cupo diario excedido");
			}

			var nuevoSaldo = saldoActual + valor;

			var mov = new Movimiento
			{
				CuentaIdFk = cta.Id,
				TipoMovimiento = dto.TipoMovimiento, // guarda tal cual lo manda Angular
				Valor = valor,                       // ya corregido positivo/negativo
				Fecha = dto.FechaUtc ?? DateTime.UtcNow,
				SaldoDisponible = nuevoSaldo
			};

			await _movs.AddAsync(mov);

			return new MovimientoDto(
				mov.Id,
				mov.Fecha,
				mov.TipoMovimiento,
				mov.Valor,
				mov.SaldoDisponible,
				cta.NumeroCuenta
			);
		}



		public async Task<IEnumerable<MovimientoDto>> GetMovimientosAsync(string? numeroCuenta = null)
		{
			List<Movimiento> movs;

			if (!string.IsNullOrWhiteSpace(numeroCuenta))
				movs = await _movs.GetByNumeroCuentaAsync(numeroCuenta);
			else
				movs = await _movs.GetAllAsync(withCuenta: true);

			return movs.Select(m => new MovimientoDto(
				m.Id,
				m.Fecha,
				m.TipoMovimiento,
				m.Valor,
				m.SaldoDisponible,
				m.Cuenta?.NumeroCuenta ?? string.Empty
			));
		}


		public async Task<ReporteDto> GenerarReporteAsync(ReporteFiltroDto f)
		{
			var cli = await _clientes.GetByClienteIdAsync(f.ClienteId)
					  ?? throw new BusinessException("Cliente no encontrado.");

			var cuentas = await _cuentas.GetByClienteAsync(cli.Id);
			var lista = new List<ReporteCuentaDto>();

			foreach (var c in cuentas)
			{
				var movs = await _movs.GetByCuentaAndDateRangeAsync(c.Id, f.DesdeUtc, f.HastaUtc);
				var saldoInicial = c.SaldoInicial;
				var totalCred = movs.Where(m => m.Valor > 0).Sum(m => m.Valor);
				var totalDeb = movs.Where(m => m.Valor < 0).Sum(m => -m.Valor);
				var saldoDisp = movs.OrderBy(m => m.Fecha).LastOrDefault()?.SaldoDisponible ?? saldoInicial;

				lista.Add(new ReporteCuentaDto(c.NumeroCuenta, c.Tipo, saldoInicial, totalCred, totalDeb, saldoDisp));
			}

			return new ReporteDto(cli.Nombre, f.DesdeUtc, f.HastaUtc, lista);
		}

		public async Task<byte[]> GenerarReportePdfAsync(ReporteFiltroDto f)
		{
			var data = await GenerarReporteAsync(f);
			return PdfFactory.CreateFromReporte(data);
		}

	}
}
