using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoApi.Application
{
	public class ClienteCreateValidator : AbstractValidator<ClienteCreateDto>
	{
		public ClienteCreateValidator()
		{
			RuleFor(x => x.ClienteId).NotEmpty().MaximumLength(50);
			RuleFor(x => x.Contrasena).MinimumLength(4);
			RuleFor(x => x.Persona.Identificacion).NotEmpty();
			RuleFor(x => x.Persona.Nombre).NotEmpty();
		}
	}

	public class CuentaCreateValidator : AbstractValidator<CuentaCreateDto>
	{
		public CuentaCreateValidator()
		{
			RuleFor(x => x.NumeroCuenta).NotEmpty();
			RuleFor(x => x.Tipo).NotEmpty();
			RuleFor(x => x.SaldoInicial).GreaterThanOrEqualTo(0);
			RuleFor(x => x.ClienteId).NotEmpty();
		}
	}

	public class MovimientoCreateValidator : AbstractValidator<MovimientoCreateDto>
	{
		public MovimientoCreateValidator()
		{
			RuleFor(x => x.NumeroCuenta).NotEmpty();
			RuleFor(x => x.TipoMovimiento).NotEmpty().Must(t => t is "Credito" or "Debito");
			RuleFor(x => x.Valor).NotEqual(0);
		}
	}
}
