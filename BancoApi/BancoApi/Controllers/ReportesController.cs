using BancoApi.Application;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/reportes")]
public class ReportesController : ControllerBase
{
	private readonly IBankingService _svc;
	public ReportesController(IBankingService svc) => _svc = svc;

	[HttpGet]
	public async Task<ActionResult<ReporteDto>> GetJson([FromQuery] string clienteId, [FromQuery] DateTime desdeUtc, [FromQuery] DateTime hastaUtc)
		=> await _svc.GenerarReporteAsync(new ReporteFiltroDto(clienteId, desdeUtc, hastaUtc));

	[HttpGet("pdf")]
	public async Task<IActionResult> GetPdf([FromQuery] string clienteId, [FromQuery] DateTime desdeUtc, [FromQuery] DateTime hastaUtc)
	{
		var bytes = await _svc.GenerarReportePdfAsync(new ReporteFiltroDto(clienteId, desdeUtc, hastaUtc));
		var base64 = Convert.ToBase64String(bytes);
		return Ok(new { base64 });
	}
}
