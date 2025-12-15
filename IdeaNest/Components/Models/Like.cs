using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;

namespace IdeaNest.Components.Models
{
    [Table("likes")]
    public class Like : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("post_id")]
        public Guid PostId { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}
