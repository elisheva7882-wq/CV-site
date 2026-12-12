namespace CVSite.Service.Models
{
    public class RepositoryModel
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string HtmlUrl { get; set; } = string.Empty;
        public string? Homepage { get; set; }
        public Dictionary<string, long> Languages { get; set; } = new();
        public int Stars { get; set; }
        public DateTimeOffset? LastCommit { get; set; }
        public int PullRequests { get; set; }
    }
}