using generadorDocuments.Infraestructure.Models;

namespace generadorDocuments.Services.contract
{
    public interface IPdfReportService
    {
        Task<byte[]> GeneratePdf(Report reportJson);
        Task<string> GetTemplate(int templateId);
        string GeneradorTemplate(string template, AnalysisJson data);
    }
}
