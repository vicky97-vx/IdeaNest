using Microsoft.AspNetCore.Identity;

namespace IdeaNest.Components.Models
{
    public class CurrentUser : IdentityUser
    {
        public string UserId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty; 
        public string? Role { get; set; } 
        public bool IsAdmin { get; set; }
        public Dictionary<string, object> Metadata { get; set; } = new();

    }
}