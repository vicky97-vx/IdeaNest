using Supabase.Postgrest.Models;
using Supabase.Postgrest.Attributes;


namespace IdeaNest.Components.Models
{
    [Table("blog_settings")]
    public class BlogSettings : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("blog_name")]
        public string BlogName { get; set; } = string.Empty;

        [Column("blog_description")]
        public string BlogDescription { get; set; } = string.Empty;

        //[Column("dark_theme")]
        //public bool DarkTheme { get; set; }

        [Column("allow_comments")]
        public bool AllowComments { get; set; }

        [Column("require_approval")]
        public bool RequireApproval { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [Column("default_post_status")]
        public string DefaultPostStatus { get; set; } = "draft";

        [Column("posts_per_page")]
        public int PostsPerPage { get; set; } = 10;

        [Column("email_notifications")]
        public bool EmailNotifications { get; set; }

        [Column("push_notifications")]

        public bool PushNotifications { get; set; }

    }
}
