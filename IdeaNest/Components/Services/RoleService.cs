using IdeaNest.Components.Models;
using Supabase.Postgrest;
using Supabase.Gotrue;
using static Supabase.Postgrest.Constants;

namespace IdeaNest.Components.Services
{
    public class RoleService
    {
        private readonly Supabase.Client _client;

        public RoleService(Supabase.Client client)
        {
            _client = client;
        }

        public async Task<string?> GetUserRoleAsync(Guid userId)
        {
            var response = await _client
                .From<UserProfile>()
                .Select("role")
                .Filter("id", Operator.Equals, userId)
                .Single();

            return response?.Role;
        }

        public bool IsAdmin(string? role) => role == "admin";
        public bool IsEditor(string? role) => role == "editor";
        public bool IsAuthor(string? role) => role == "author";
        public bool IsReader(string? role) => role == "reader";
    }
}