using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace IdeaNest.Components.Models
{
    [Table("post_stats")]
    public class PostStats : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("post_id")]
        public Guid PostId { get; set; }

        [Column("views")]
        public int Views { get; set; }

        [Column("likes")]
        public int Likes { get; set; }

        [Column("comments_count")]
        public int CommentsCount { get; set; }

        [Column("last_viewed_at")]
        public DateTime LastViewedAt { get; set; } = DateTime.UtcNow;
    }
}
