using Microsoft.EntityFrameworkCore;
using Supabase.Postgrest.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace IdeaNest.Components.Models
{
    [Table("PostAnalyticsView")]
    public class PostAnalyticsView : BaseModel
    {
        [Supabase.Postgrest.Attributes.PrimaryKey("post_id", false)]
        public string PostId { get; set; } = string.Empty;

        [Column("title")]
        public string Title { get; set; } = string.Empty;

        [Column("views")]
        public int Views { get; set; }

        [Column("comments")]
        public int Comments { get; set; }

        [Column("reactions")]
        public int Reactions { get; set; }
    }

}
