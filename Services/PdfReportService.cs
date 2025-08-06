using generadorDocuments.Infraestructure.Models;
using generadorDocuments.Services.contract;
using iText.Html2pdf;
using iText.Kernel.Pdf;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;

namespace generadorDocuments.Services
{
    public class PdfReportService : IPdfReportService
    {
        private readonly IConfiguration _configuration;

        public PdfReportService(IConfiguration appSettings)
        {
            _configuration = appSettings;
        }

        public async Task<byte[]> GeneratePdf(Report reportJson)
        {
            try
            {
                var idReport = int.Parse(_configuration["Template:ReportVulnerability"]);

                string htmlTemplate = await GetTemplate(idReport);

                string populatedHtml = GeneradorTemplate(htmlTemplate, reportJson.UploadData);

                // 3. Generar PDF desde HTML
                using var ms = new MemoryStream();
                var writer = new PdfWriter(ms);
                var pdf = new PdfDocument(writer);
                HtmlConverter.ConvertToPdf(populatedHtml, pdf, new ConverterProperties());
                pdf.Close();

                return ms.ToArray();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar el PDF: {ex.Message}", ex);
            }

        }

        public async Task<string> GetTemplate(int templateId)
        {      
            try {
                var connectionString = _configuration["ConnectionStrings:SqlServerConnection"];
                var sp = _configuration["Template:GetHtmlTemplate"];

                using var conn = new SqlConnection(connectionString);
                using var cmd = new SqlCommand(sp, conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@TemplateId", templateId);

                await conn.OpenAsync();

                var result = await cmd.ExecuteScalarAsync();
                return result?.ToString() ?? throw new Exception("Template not found");
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al ejecutar el procedimiento almacenado en la base de datos.", ex);
            }
        }
        
        public string GeneradorTemplate(string templateBase64, AnalysisJson data)
        {
            string template = Encoding.UTF8.GetString(Convert.FromBase64String(templateBase64));

            template = template.Replace("{{fecha}}", DateTime.Now.ToString("yyyy-MM-dd"));

            // Armar las filas de la tabla
            var filas = new StringBuilder();
            var detallesVulnerabilidades = new StringBuilder();

            foreach (var dll in data.Data)
            {
                string estado = dll.vulnerabilities.Count == 0 ? "Seguro" : "Vulnerable";
                string detalles = dll.vulnerabilities.Count == 0
                    ? "No vulnerabilities detected"
                    : string.Join("<br>", dll.vulnerabilities.Select(v => $"{v.id} - {v.title}"));

                filas.AppendLine($"<tr><td>{dll.dllName}</td><td>{estado}</td><td>{detalles}</td></tr>");

                if (dll.vulnerabilities.Count > 0)
                {
                    foreach (var v in dll.vulnerabilities)
                    {
                        detallesVulnerabilidades.AppendLine($@"
                            <div class='vulnerabilidad'>
                                <h3>{dll.dllName}</h3>
                                <h4>{v.title}</h4>
                                <p style='text-align: justify;'><strong>Descripción:</strong> {v.description}</p>
                                <p><strong>Severidad:</strong> {v.severity}</p>
                                <p><strong>Recomendación:</strong> {v.recommendation}</p>
                                <br>
                            </div>
                        ");
                    }
                }
                else
                {
                    detallesVulnerabilidades.AppendLine($@"
                        <div class='vulnerabilidad'>
                            <h3>{dll.dllName}</h3>
                            <p>No vulnerabilities detected</p>
                            <br>
                        </div>
                    ");
                }
            }
            template = template.Replace("{{filas_resultado}}", filas.ToString());
            template = template.Replace("{{vulnerabilidades}}", detallesVulnerabilidades.ToString());

            return template;
        }                
    }
}
