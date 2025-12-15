//using Supabase.Gotrue;
//using System.Threading.Tasks;
//using IdeaNest.Components.Models;

//namespace IdeaNest.Components.Services
//{
//    public class UserState
//    {
//        private readonly AuthService _authService;

//        public UserState(AuthService authService)
//        {
//            _authService = authService;
//        }

//        public User? CurrentUser { get; private set; }

//        public async Task InitializeAsync()
//        {
//            CurrentUser = await _authService.GetCurrentUserAsync();
//        }

//        public async Task RefreshAsync()
//        {
//            CurrentUser = await _authService.GetCurrentUserAsync();
//        }

//        public bool IsLoggedIn => CurrentUser != null;

//    }
//}


using Supabase.Gotrue;
using System.Threading.Tasks;
using IdeaNest.Components.Models;

namespace IdeaNest.Components.Services
{
    public class UserState
    {
        private readonly AuthService _authService;

        public UserState(AuthService authService)
        {
            _authService = authService;
        }

        public User? CurrentUser { get; private set; }

        // NEW: store supabase uid
        public string? UserId { get; private set; }

        // NEW: store email
        public string? Email { get; private set; }

        // NEW: store name if available
        public string? Name { get; private set; }

        // Load user from AuthService
        public async Task InitializeAsync()
        {
            await LoadUserAsync();
        }

        public async Task RefreshAsync()
        {
            await LoadUserAsync();
        }

        private async Task LoadUserAsync()
        {
            CurrentUser = await _authService.GetCurrentUserAsync();

            if (CurrentUser != null)
            {
                UserId = CurrentUser.Id;  // supabase auth.uid()
                Email = CurrentUser.Email;

                Name = null;

                if (CurrentUser.UserMetadata is Dictionary<string, object> metaDict)
                {
                    if (metaDict.TryGetValue("name", out var nameObj) && nameObj != null)
                        Name = nameObj.ToString();
                    else if (metaDict.TryGetValue("full_name", out var fullNameObj) && fullNameObj != null)
                        Name = fullNameObj.ToString();
                }
            }
            else
            {
                UserId = null;
                Email = null;
                Name = null;
            }
        }

        public bool IsLoggedIn => CurrentUser != null;
    }
}
