using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace IdeaNest.Components.Models
{
    [Table("blogs")]
    public class BlogPost : BaseModel
    {
        [PrimaryKey("id", true)]
        public Guid Id { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("title")]
        public string Title { get; set; } = string.Empty;

        [Column("content")]
        public string Content { get; set; } = string.Empty;

        [Column("snippet")]
        public string Snippet { get; set; } = string.Empty;

        [Column("author")]
        public string Author { get; set; } = string.Empty;

        [Column("published_on")]
        public DateTime PublishedOn { get; set; } = DateTime.UtcNow;

        [Column("cover_image_url")]
        public string CoverImageUrl { get; set; } = string.Empty;

        [Column("status")]
        public string Status { get; set; } = "pending";

        [Column("summary")]
        public string Summary { get; set; } = string.Empty;

        [Column("created_on")]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        [Column("deleted")]
        public bool? Deleted { get; set; } = false;

        [Column("viewed_at")]
        public DateTime ViewedAt { get; set; } = DateTime.UtcNow;

        [Column("is_draft")]
        public bool IsDraft { get; set; } = true;

        [Column("is_published")]
        public bool IsPublished { get; set; } = true;

        [Column("meta_title")]
        public string? MetaTitle { get; set; }

        [Column("meta_description")]
        public string? MetaDescription { get; set; }

        [Column("category_id")]
        public Guid CategoryId { get; set; }

        [Column("category_name")]
        public string CategoryName{ get; set; } = string.Empty;

        [Column("tags")]
        public List<string> Tags { get; set; } = new();

        [Column("moderator_note")]
        public string? ModeratorNote { get; set; }

        [Column("slug")]
        public string Slug { get; set; } = string.Empty;

    }

    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }
    }
}