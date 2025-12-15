//using IdeaNest.Components.DTOs;
//using IdeaNest.Components.Models;
//using Supabase;
////using Supabase.Gotrue;
//using Supabase.Postgrest.Exceptions;


//namespace IdeaNest.Components.Services
//{
//    public class RegisterService
//    {
//        private readonly Client _client;

//        public RegisterService(Client client)
//        {
//            _client = client;
//        }

//        public async Task<(bool Success, string Message)> RegisterUserAsync(RegisterDto dto)
//        {
//            try
//            {
//                // 1️⃣ STEP: Sign Up (creates auth user)
//                var authResponse = await _client.Auth.SignUp(dto.Email, dto.Password);

//                if (authResponse.User == null)
//                    return (false, "Failed to create Auth User");

//                // 2️⃣ STEP: Sign In (required to get Access Token in v1)
//                var signInResponse = await _client.Auth.SignIn(dto.Email, dto.Password);

//                if (signInResponse?.User == null || string.IsNullOrEmpty(signInResponse.AccessToken))
//                    return (false, "Auth user not confirmed yet. Try again.");

//                // 3️⃣ DEBUG LOGS (IMPORTANT)
//                Console.WriteLine($"User ID: {signInResponse?.User?.Id}");
//                Console.WriteLine($"Access Token: {signInResponse?.AccessToken}");

//                // 4️⃣ SAVE PROFILE
//                await _client.From<UserProfile>().Insert(new UserProfile
//                {
//                    Id = signInResponse.User.Id,  // MUST BE STRING (NOT Guid!)
//                    FullName = dto.FullName,
//                    UserName = dto.Username,
//                    Email = dto.Email,
//                    Role = "Reader",
//                    ThemePreference = "light"
//                });

//                return (true, "User registered successfully");
//            }
//            catch (PostgrestException ex)
//            {
//                return (false, $"Database Error: {ex.Message}");
//            }
//            catch (Exception ex)
//            {
//                return (false, $"Unexpected Error: {ex.Message}");
//            }
//        }


//    }
//}
