using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;


namespace IdeaNest.Components.Models
{
    [Table("post_logs")]
    public class ScheduledPostLog : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Column("post_id")]
        public Guid PostId { get; set; }

        [Column("action")]
        public string Action { get; set; } = string.Empty; // e.g., "Published"

        [Column("timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [Column("details")]
        public string? Details { get; set; }

    }
}
