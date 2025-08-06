namespace generadorDocuments.Infraestructure.Models
{
    public class TemplateHtml
    {
        public int TemplateId { get; set; }
    }

    public class Report
    {
        public AnalysisJson UploadData { get; set; }
    }

    public class AnalysisJson
    {
        public string message { get; set; }
        public List<LibraryInfo> Data { get; set; }
    }

    public class LibraryInfo
    {
        public string dllName { get; set; }
        public string nameSpace { get; set; }
        public List<VulnerabilityInfo> vulnerabilities { get; set; }
    }

    public class VulnerabilityInfo
    {
        public string id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string severity { get; set; }
        public string recommendation { get; set; }


    }
}
