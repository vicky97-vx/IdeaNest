using Supabase;
using Supabase.Gotrue;
using IdeaNest.Components.Models;
using Supabase.Interfaces;
using Blazored.LocalStorage;
using Microsoft.Extensions.Configuration;


namespace IdeaNest.Components.Services
{
    public class SupabaseService
    {
        private readonly Supabase.Client _client;
        private readonly ILocalStorageService _localStorage;
        private readonly IConfiguration _config;


        public SupabaseService(IConfiguration config, ILocalStorageService localStorage)
        {
            _config = config;
            _localStorage = localStorage;

            var url = config["Supabase:Url"] ?? "https://tnvsnsypdxbzfzhqiqvu.supabase.co";
            var key = config["Supabase:Key"] ?? "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InRudnNuc3lwZHhiemZ6aHFpcXZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NTc1Njc0NTEsImV4cCI6MjA3MzE0MzQ1MX0.bRojzcK9jq7D2beFwHWMJ54s4QmV7rN80dIzKFyQ7fc";

            var options = new SupabaseOptions
            {
                AutoConnectRealtime = true,
                //AutoRefreshToken = true,
            };

            _client = new Supabase.Client(url, key, options);
            //Initialize().Wait();
        }

        public async Task InitializeAsync()
        {
            var access = await _localStorage.GetItemAsStringAsync("supabase_access");
            var refresh = await _localStorage.GetItemAsStringAsync("supabase_refresh");

            if (!string.IsNullOrWhiteSpace(access))
            {
                Console.WriteLine("⚠️ Supabase v1 cannot auto-restore session from token. User must re-login.");

            }
        }




        public Supabase.Client Client => _client;

        // ✅ Register new user
        public async Task<User?> RegisterAsync(string email, string password)
        {
            var session = await _client.Auth.SignUp(email, password);

            if (session?.User != null)
            {
                await _localStorage.SetItemAsync("supabase_token", session.AccessToken);
                await _localStorage.SetItemAsStringAsync("supabase_refresh", session.RefreshToken);

            }


            return session?.User;
            
        }

        // ✅ Login existing user
        public async Task<User?> LoginAsync(string email, string password)
        {
            var session = await _client.Auth.SignIn(email, password);

            if (session?.User != null)
            {
                await _localStorage.SetItemAsync("supabase_token", session.AccessToken);
                await _localStorage.SetItemAsStringAsync("supabase_refresh", session.RefreshToken);

            }


            return session?.User;           

        }

        // 🔹 Save session token locally
        //private async Task SaveSessionAsync(Session session)
        //{
        //    await _localStorage.SetItemAsync("supabase_token", session.AccessToken);
        //}

        // 🔹 Logout
        public async Task LogoutAsync()
        {
            await _localStorage.RemoveItemAsync("supabase_access");
            await _localStorage.RemoveItemAsync("supabase_refresh");
            await _client.Auth.SignOut();
        }


        // ✅ Get current user
        public User? GetCurrentUser() => _client.Auth.CurrentUser;
    }

}

