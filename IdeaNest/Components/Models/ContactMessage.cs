using Supabase.Postgrest.Models;
using Supabase.Postgrest.Attributes;

namespace IdeaNest.Components.Models
{
    [Table("contact_messages")]
    public class ContactMessage : BaseModel
    {
        [PrimaryKey("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Column("subject")]
        public string Subject { get; set; } = string.Empty;

        [Column("message")]
        public string Message { get; set; } = string.Empty;

        [Column("created_on")]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        [Column("submitted_on")]
        public DateTime SubmittedOn { get; set; } = DateTime.UtcNow;

        [Column("is_read")]
        public bool IsRead { get; set; } = false;

        [Column("is_resolved")]
        public bool IsResolved { get; set; } = false;
    }
}
