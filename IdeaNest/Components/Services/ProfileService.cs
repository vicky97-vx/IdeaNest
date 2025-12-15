using Supabase;
using Supabase.Postgrest;
using Supabase.Postgrest.Models;
using System.Threading.Tasks;
using IdeaNest.Components.Pages;
using IdeaNest.Components.Models;

namespace IdeaNest.Components.Services
{
    public class ProfileService
    {
        private readonly Supabase.Client _client;

        public ProfileService(Supabase.Client client)
        {
           _client = client;
        }

        public async Task<UserProfile?> GetProfileAsync(string userId)
        {
            var response = await _client
                .From<UserProfile>()
                .Filter("user_id", Supabase.Postgrest.Constants.Operator.Equals, userId)
                .Single();
            return response;             
        }

        public async Task<bool> UpdateProfileAsync(UserProfile profile)
        {

            try
            {
                var response = await _client
                    .From<UserProfile>()
                    .Filter("user_id", Supabase.Postgrest.Constants.Operator.Equals, profile.Id)
                    .Update(profile);

                return response.Models.Count > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating profile: {ex.Message}");
                return false;
            }
        }    
    }
}