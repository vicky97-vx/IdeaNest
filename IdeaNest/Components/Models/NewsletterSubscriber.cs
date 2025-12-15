using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace IdeaNest.Components.Models
{
    [Table("newsletter_subscribers")]
    public class NewsletterSubscriber : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Column("subscribed_on")]
        public DateTime SubscribedOn { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; }
    }
}
