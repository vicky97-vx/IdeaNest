using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace IdeaNest.Components.Models
{
    
        [Table("blog_reactions")]
        public class BlogReaction : BaseModel
        {
            [PrimaryKey("id")]
            public Guid Id { get; set; }

            [Column("post_id")]
            public Guid PostId { get; set; }

            [Column("user_id")]
            public string UserId { get; set; } = string.Empty;

            [Column("reaction")]
            public string Reaction { get; set; } = string.Empty;

            [Column("created_at")]
            public DateTime CreatedOn { get; set; }

            [Column("viewed_at")]
            public DateTime ViewedAt { get; set; } = DateTime.UtcNow;
    }
    
}
