using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace IdeaNest.Components.Models
{
    [Table("users")]
    public class AppUser : BaseModel
    {
        [PrimaryKey("id")]
        public Guid Id { get; set; }

        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Column("full_name")]
        public string FullName { get; set; } = string.Empty;

        [Column("role")]
        public string Role { get; set; } = "user"; // default

    }
}
