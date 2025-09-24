using Microsoft.EntityFrameworkCore;
using BancoApi.Domain;

namespace BancoApi.Infrastructure
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

		public DbSet<Cliente> Clientes => Set<Cliente>();
		public DbSet<Cuenta> Cuentas => Set<Cuenta>();
		public DbSet<Movimiento> Movimientos => Set<Movimiento>();

		protected override void OnModelCreating(ModelBuilder m)
		{
			m.Entity<Persona>().HasIndex(p => p.Identificacion).IsUnique();

			m.Entity<Cliente>(e =>
			{
				e.HasIndex(c => c.ClienteId).IsUnique();
				e.Property(c => c.ContrasenaHash).IsRequired();
			});

			m.Entity<Cuenta>(e =>
			{
				e.HasIndex(c => c.NumeroCuenta).IsUnique();
				e.Property(c => c.SaldoInicial).HasColumnType("decimal(18,2)");
				e.HasOne(c => c.Cliente).WithMany(c => c.Cuentas).HasForeignKey(c => c.ClienteIdFk);
			});

			m.Entity<Movimiento>(e =>
			{
				e.Property(mo => mo.Valor).HasColumnType("decimal(18,2)");
				e.Property(mo => mo.SaldoDisponible).HasColumnType("decimal(18,2)");
				e.HasOne(mo => mo.Cuenta).WithMany(c => c.Movimientos).HasForeignKey(mo => mo.CuentaIdFk);
			});
		}
	}
}
