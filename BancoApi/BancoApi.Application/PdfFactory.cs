using BancoApi.Application;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoApi.Infrastructure
{
	public static class PdfFactory
	{
		public static byte[] CreateFromReporte(ReporteDto r)
		{
			var doc = Document.Create(container =>
			{
				container.Page(page =>
				{
					page.Margin(20);
					page.Header().Text($"Estado de Cuenta - {r.Cliente}").SemiBold().FontSize(16);
					page.Content().Table(t =>
					{
						t.ColumnsDefinition(c => { c.RelativeColumn(3); c.RelativeColumn(2); c.RelativeColumn(2); c.RelativeColumn(2); c.RelativeColumn(2); });
						t.Header(h => {
							h.Cell().Text("Cuenta");
							h.Cell().Text("Tipo");
							h.Cell().Text("Inicial");
							h.Cell().Text("Créditos");
							h.Cell().Text("Débitos");
						});
						foreach (var cta in r.Cuentas)
						{
							t.Cell().Text(cta.NumeroCuenta);
							t.Cell().Text(cta.Tipo);
							t.Cell().Text(cta.SaldoInicial.ToString("N2"));
							t.Cell().Text(cta.TotalCreditos.ToString("N2"));
							t.Cell().Text(cta.TotalDebitos.ToString("N2"));
						}
					});
					page.Footer().AlignCenter().Text($"Rango: {r.DesdeUtc:yyyy-MM-dd} - {r.HastaUtc:yyyy-MM-dd}");
				});
			});
			return doc.GeneratePdf();
		}
	}
}
