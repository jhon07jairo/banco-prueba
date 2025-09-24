using BancoApi.Application;
using BancoApi.Domain;
using Microsoft.AspNetCore.Mvc;

namespace BancoApi.Controllers
{
	[ApiController]
	[Route("api/cuentas")]
	public class CuentasController : ControllerBase
	{
		private readonly IBankingService _svc;
		public CuentasController(IBankingService svc) => _svc = svc;

		[HttpPost]
		public async Task<IActionResult> Create([FromBody] CuentaCreateDto dto)
			=> Ok(await _svc.CrearCuentaAsync(dto));

		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			// Esto debe devolver DTOs y no entidades de EF
			var cuentas = await _svc.GetAllCuentasAsync();
			return Ok(cuentas);
		}

		[HttpPut("{id:guid}")]
		public async Task<IActionResult> Update(Guid id, [FromBody] CuentaUpdateDto dto)
		=> Ok(await _svc.ActualizarCuentaAsync(id, dto));

		[HttpDelete("{id:guid}")]
		public async Task<IActionResult> Delete(Guid id)
		{
			await _svc.EliminarCuentaAsync(id);
			return NoContent();
		}
	}
}
