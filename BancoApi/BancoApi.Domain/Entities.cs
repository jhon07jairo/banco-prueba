namespace BancoApi.Domain
{
	public abstract class BaseEntity
	{
		public Guid Id { get; set; } = Guid.NewGuid();
		public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
	}

	public class Persona : BaseEntity
	{
		public string Nombre { get; set; } = null!;
		public string Genero { get; set; } = null!;      // "F" | "M" | etc.
		public int Edad { get; set; }
		public string Identificacion { get; set; } = null!;
		public string Direccion { get; set; } = null!;
		public string Telefono { get; set; } = null!;
	}

	public class Cliente : Persona
	{
		public string ClienteId { get; set; } = null!;   // clave única visible
		public string ContrasenaHash { get; set; } = null!;
		public bool Estado { get; set; } = true;

		public ICollection<Cuenta> Cuentas { get; set; } = new List<Cuenta>();
	}

	public class Cuenta : BaseEntity
	{
		public string NumeroCuenta { get; set; } = null!;  // única
		public string Tipo { get; set; } = null!;          // "Ahorro" | "Corriente"
		public decimal SaldoInicial { get; set; }
		public bool Estado { get; set; } = true;

		public Guid ClienteIdFk { get; set; }	
		public Cliente Cliente { get; set; } = null!;

		public ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
	}

	public class Movimiento : BaseEntity
	{
		public DateTime Fecha { get; set; } = DateTime.UtcNow;
		public string TipoMovimiento { get; set; } = null!;   // "Credito" | "Debito"
		public decimal Valor { get; set; }                    // +crédito / -débito
		public decimal SaldoDisponible { get; set; }          // post-transacción

		public Guid CuentaIdFk { get; set; }
		public Cuenta Cuenta { get; set; } = null!;
	}
}
