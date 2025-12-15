using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;

namespace IdeaNest.Components.Models
{
    [Table("notification_preferences")]
    public class NotificationPreferences : BaseModel
    {
        
       
            [PrimaryKey("id")]
            public Guid Id { get; set; }

            [Column("user_id")]
            public Guid UserId { get; set; }

            [Column("notify_comments")]
            public bool NotifyComments { get; set; }

            [Column("notify_replies")]
            public bool NotifyReplies { get; set; }

            [Column("newsletter")]
            public bool Newsletter { get; set; }

        
    }
}
