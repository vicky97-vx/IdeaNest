using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace IdeaNest.Components.Models
{
       [Table("comments")]
        public class Comment : BaseModel
        {
            [PrimaryKey("id")]
            public Guid Id { get; set; }

            [Column("post_id")]
            public Guid PostId { get; set; }

            [Column("user_id")]
            public string UserId { get; set; }

            [Column("author")]
            public string Author { get; set; } = string.Empty;

            [Column("content")]
            public string Content { get; set; } = string.Empty;

            [Column("created_on")]
            public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

            [Column("updated_at")]
            public DateTime UpdatedAt { get; set; }

            [Column("replies")]
            public List<Comment> Replies { get; set; } = new();

            [Column("parent_comment_id")]
            public Guid? ParentCommentId { get; set; }

            [Column("status")]

            public string Status { get; set; } = "pending";

            [Column("viewed_at")]
            public DateTime ViewedAt { get; set; } = DateTime.UtcNow;

            [Column("is_flagged")]
            public bool IsFlagged { get; set; }

            [Column("is_deleted")]
            public bool IsDeleted { get; set; }

          

    }


}
