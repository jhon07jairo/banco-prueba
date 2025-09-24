namespace BancoApi.Application
{
	public record PersonaDto(string Nombre, string Genero, int Edad, string Identificacion, string Direccion, string Telefono);

	public record ClienteCreateDto(PersonaDto Persona, string ClienteId, string Contrasena);

	public record ClienteDto(Guid Id, string ClienteId, bool Estado, PersonaDto Persona);

	public record CuentaCreateDto(string NumeroCuenta, string Tipo, decimal SaldoInicial, bool Estado, string ClienteId);

	public record CuentaDto(Guid Id, string NumeroCuenta, string Tipo, decimal SaldoInicial, bool Estado, string ClienteId);

	public record MovimientoCreateDto(string NumeroCuenta, string TipoMovimiento, decimal Valor, DateTime? FechaUtc);

	public record MovimientoDto(Guid Id, DateTime Fecha, string TipoMovimiento, decimal Valor, decimal SaldoDisponible, string NumeroCuenta);

	public record ReporteFiltroDto(string ClienteId, DateTime DesdeUtc, DateTime HastaUtc);

	public record ReporteCuentaDto(string NumeroCuenta, string Tipo, decimal SaldoInicial, decimal TotalCreditos, decimal TotalDebitos, decimal SaldoDisponible);

	public record ReporteDto(string Cliente, DateTime DesdeUtc, DateTime HastaUtc, List<ReporteCuentaDto> Cuentas);

	public record ClienteUpdateDto(PersonaDto Persona, bool Estado);

	public record CuentaUpdateDto(string Tipo, decimal SaldoInicial, bool Estado);


}
