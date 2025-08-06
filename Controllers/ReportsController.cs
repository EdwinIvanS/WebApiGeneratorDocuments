using generadorDocuments.Infraestructure.Models;
using generadorDocuments.Services.contract;
using Microsoft.AspNetCore.Mvc;

namespace generadorDocuments.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IPdfReportService _reportService;

        public ReportsController(IPdfReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> GenerateReport([FromBody] Report reportJson)
        {
            if (reportJson == null || reportJson.UploadData == null)
                return BadRequest("El objeto no es valido o esta vacio");

            var pdfBytes = await _reportService.GeneratePdf(reportJson);

            return File(pdfBytes, "application/pdf", "VulnerabilityReport.pdf");
        }
    }
}
