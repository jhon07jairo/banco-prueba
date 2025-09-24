using Xunit;
using Moq;
using BancoApi.Application;
using BancoApi.Domain;

public class BankingServiceTests
{
	private readonly Mock<IClientesRepository> _clientes = new();
	private readonly Mock<ICuentasRepository> _cuentas = new();
	private readonly Mock<IMovimientosRepository> _movs = new();
	private readonly BankingService _svc;

	public BankingServiceTests()
	{
		_svc = new BankingService(_clientes.Object, _cuentas.Object, _movs.Object);
	}

	[Fact]
	public async Task RegistrarMovimientoAsync_SaldoInsuficiente_ThrowBusinessException()
	{
		// Arrange
		var cuenta = new Cuenta
		{
			Id = Guid.NewGuid(),
			NumeroCuenta = "123",
			Estado = true,
			SaldoInicial = 100,
			Movimientos = new List<Movimiento>() // sin movimientos
		};

		_cuentas.Setup(x => x.GetByNumeroAsync("123", true))
				.ReturnsAsync(cuenta);

		var dto = new MovimientoCreateDto("123", "Retiro", -200, null);

		// Act & Assert
		var ex = await Assert.ThrowsAsync<BusinessException>(() => _svc.RegistrarMovimientoAsync(dto));
		Assert.Equal("Saldo no disponible", ex.Message);
	}

	[Fact]
	public async Task RegistrarMovimientoAsync_LimiteDiarioExcedido_ThrowBusinessException()
	{
		// Arrange
		var cuenta = new Cuenta
		{
			Id = Guid.NewGuid(),
			NumeroCuenta = "456",
			Estado = true,
			SaldoInicial = 5000,
			Movimientos = new List<Movimiento>()
		};

		_cuentas.Setup(x => x.GetByNumeroAsync("456", true))
				.ReturnsAsync(cuenta);

		// El mock devuelve que ya se retiraron 950 en el día
		_movs.Setup(x => x.TotalDebitosHoyAsync(cuenta.Id, It.IsAny<DateTime>()))
			 .ReturnsAsync(950);

		var dto = new MovimientoCreateDto("456", "Retiro", -100, null);

		// Act & Assert
		var ex = await Assert.ThrowsAsync<BusinessException>(() => _svc.RegistrarMovimientoAsync(dto));
		Assert.Equal("Cupo diario excedido", ex.Message);
	}
}
