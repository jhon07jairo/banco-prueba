using BancoApi.Application;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/movimientos")]
public class MovimientosController : ControllerBase
{
	private readonly IBankingService _svc;
	public MovimientosController(IBankingService svc) => _svc = svc;

	[HttpPost]
	public async Task<IActionResult> Create([FromBody] MovimientoCreateDto dto)
	{
		try
		{
			var mov = await _svc.RegistrarMovimientoAsync(dto);
			return Ok(mov);
		}
		catch (BusinessException ex) // ⚡ reglas de negocio
		{
			return BadRequest(new { message = ex.Message });
		}
		catch (Exception ex) // ⚡ errores inesperados
		{
			return StatusCode(500, new { message = "Error interno", detail = ex.Message });
		}
	}

	[HttpGet]
	public async Task<ActionResult<IEnumerable<MovimientoDto>>> Get([FromQuery] string? numeroCuenta)
	{
		var data = await _svc.GetMovimientosAsync(numeroCuenta);
		return Ok(data);
	}
}
