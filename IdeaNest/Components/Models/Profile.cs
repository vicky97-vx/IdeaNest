using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

namespace IdeaNest.Components.Models
{

    [Table("userprofile")]
    public class UserProfile: BaseModel
    {
        [PrimaryKey("id", false)]
        public string Id { get; set; }


        [Column("username")]
        public string UserName { get; set; } = string.Empty;

        [Column("full_name")]
        public string FullName { get; set; } = string.Empty;

        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Column("avatar_url")]
        public string AvatarUrl { get; set; } = string.Empty;

        [Column("bio")]
        public string Bio { get; set; } = string.Empty;

        [Column("social_links")]
        public Dictionary<string, string> SocialLinks { get; set; } = new();

        [Column("role")]
        public string Role { get; set; } = string.Empty;

        [Column("theme_preference")]
        public string ThemePreference { get; set; } = string.Empty;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

    }
}
