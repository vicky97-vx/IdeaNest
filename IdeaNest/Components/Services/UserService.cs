using IdeaNest.Components.Models;
using Supabase;
using Supabase.Postgrest;
using Supabase.Postgrest.Models;

namespace IdeaNest.Components.Services
{
    public class UserService
    {
        private readonly Supabase.Client _client;

        public UserService(Supabase.Client client)
        {
            _client = client;
        }

        // ✅ Get all users
        public async Task<List<AppUser>> GetAllCurrentUsersAsync()
        {
            var response = await _client
                .From<AppUser>()
                .Select("*")
                .Get();

            return response.Models ?? new List<AppUser>();
        }

        // ✅ Count users
        public async Task<int> UserCountAsync()
        {
            var response = await _client
                .From<AppUser>()
                .Select("id")
                .Get();

            return response.Models?.Count ?? 0;
        }

        // ✅ Get single user by ID
        public async Task<AppUser?> GetUserByIdAsync(Guid id)
        {
            var response = await _client
                .From<AppUser>()
                .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, id)
                .Get();

            return response.Models.FirstOrDefault();
        }

        // ✅ Update user role safely
        public async Task<bool> UpdateUserRoleAsync(Guid id, string newRole)
        {
            var response = await _client
                .From<AppUser>()
                .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, id)
                .Get();

            var user = response.Models.FirstOrDefault();
            if (user == null)
                return false;

            user.Role = newRole;

            var updateResponse = await _client
                .From<AppUser>()
                .Update(user);

            return updateResponse.Models.Any();
        }

        // ✅ Optional: Get users by role
        public async Task<List<AppUser>> GetUsersByRoleAsync(string role)
        {
            var response = await _client
                .From<AppUser>()
                .Filter("role", Supabase.Postgrest.Constants.Operator.Equals, role)
                .Get();

            return response.Models ?? new List<AppUser>();
        }
    }
}