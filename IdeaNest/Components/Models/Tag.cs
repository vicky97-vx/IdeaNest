using System;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IdeaNest.Components.Models
{
    [Supabase.Postgrest.Attributes.Table("tags")]
    public class Tag : BaseModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(50)]
       
        public string Name { get; set; } = string.Empty;

        [MaxLength(250)]
        
        public string Description { get; set; } = string.Empty;

        
        [MaxLength(20)]
        public string Color { get; set; } = "#2196F3"; // Default blue color

        
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        
        public int UsageCount {  get; set; } 
    }
}
