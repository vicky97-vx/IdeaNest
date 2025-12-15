using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace IdeaNest.Components.Models
{
    [Table("categories")]
    public class Category : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;



        [Column("icon")]
        public string Icon { get; set; } = "Category"; // default Material icon

        [Column("color")]
        public string Color { get; set; } = "Primary";

        [Column("description")]
        public string? Description { get; set; }

        [Column("image_url")]
        public string ImageUrl { get; set; }

        [Column("slug")]
        public string Slug { get; set; } = string.Empty;

        [Column("created_on")]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    

     public override string ToString()
        {
            return Name;
        }
    }
}