using BancoApi.Application;
using Microsoft.AspNetCore.Mvc;

namespace BancoApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]   // 👈 Esto asegura que la ruta sea /api/clientes
	public class ClientesController : ControllerBase
	{
		private readonly IBankingService _svc;

		public ClientesController(IBankingService svc)
		{
			_svc = svc;
		}

		[HttpPost]   // 👈 Esto permite POST en /api/clientes
		public async Task<IActionResult> Create([FromBody] ClienteCreateDto dto)
		{
			var cliente = await _svc.CrearClienteAsync(dto);
			return Ok(cliente);
		}
		// ✅ GET: api/clientes
		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			// Esto debe devolver DTOs y no entidades de EF
			var clientes = await _svc.GetAllClientesAsync();
			return Ok(clientes);
		}

		[HttpPut("{id:guid}")]
		public async Task<IActionResult> Update(Guid id, [FromBody] ClienteUpdateDto dto)
		{
			var cliente = await _svc.ActualizarClienteAsync(id, dto);
			return Ok(cliente);
		}

		[HttpDelete("{id:guid}")]
		public async Task<IActionResult> Delete(Guid id)
		{
			await _svc.EliminarClienteAsync(id);
			return NoContent();
		}
	}
}
