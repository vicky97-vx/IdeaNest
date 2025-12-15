namespace IdeaNest.Components.Models
{
    public class PostAnalyticsDto
    {
        public Guid PostId { get; set; } // real Guid for UI binding
        public string Title { get; set; } = string.Empty;
        public int Views { get; set; }
        public int Comments { get; set; }
        public int Reactions { get; set; }
    }
}
