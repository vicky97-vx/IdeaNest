////using Blazored.LocalStorage;
//using IdeaNest.Components.Models;
//using IdeaNest.Components.Pages;
//using IdeaNest.Components.Services;
//using Microsoft.JSInterop;
//using Supabase;
//using Supabase.Gotrue;
//using Supabase.Interfaces;
//using System.Text.Json;
//using Blazored.SessionStorage;
//using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;


//namespace IdeaNest.Components.Services
//{
//    public class AuthService
//    {
//        private readonly Supabase.Client _client;
//        //private readonly ILocalStorageService _localStorage;
//        private const string SessionKey = "supabase_session";
//        private readonly IJSRuntime _jsRuntime;
//        private readonly IConfiguration _config;
//        private readonly ProtectedSessionStorage _sessionStorage;

//        //private readonly SupabaseService _supabaseService;

//        public Supabase.Client Client => _client;

//        public AuthService(Supabase.Client client, ProtectedSessionStorage sessionStorage, IConfiguration config)                //ILocalStorageService localStorage, IJSRuntime jsRuntime
//        {
//            //_supabaseService = supabaseService;
//            _client = client;
//            //_localStorage = localStorage;
//            //_jsRuntime = jsRuntime;
//            _config = config;
//            _sessionStorage = sessionStorage;
//        }

//        // ✅ Register a new user
//        //public async Task<Session?> RegisterAsync(string email, string password, string? fullName, string? userName)
//        //{
//        //    try
//        //    {
//        //        var session= await _client.Auth.SignUp(email, password);

//        //        if (session == null)
//        //            throw new Exception("Signup returned null session.");

//        //        await _client.Auth.Update(new UserAttributes
//        //        {
//        //            Data = new Dictionary<string, object>
//        //            {
//        //                { "full_name", fullName },
//        //                { "user_name", userName }
//        //            }
//        //        });
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        Console.WriteLine($"Error in RegisterAsync: {ex.Message}");
//        //        throw;
//        //    }
//        //}


//        public async Task<Session?> RegisterAsync(string email, string password, string? fullName, string? userName)
//        {
//            try
//            {
//                // Step 1: Sign up the user
//                var session = await _client.Auth.SignUp(email, password);

//                if (session == null)
//                    throw new Exception("Signup returned null session.");

//                // Step 2: Update metadata
//                await _client.Auth.Update(new UserAttributes
//                {
//                    Data = new Dictionary<string, object>
//            {
//                { "full_name", fullName },
//                { "user_name", userName }
//            }
//                });

//                // MUST return the session
//                return session;
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error in RegisterAsync: {ex.Message}");
//                throw;
//            }
//        }

//        // ✅ Login existing user
//        //public async Task<User?> LoginAsync(string email, string password)
//        //{
//        //    var session = await _client.Auth.SignIn(email, password);
//        //    if (session?.User != null)
//        //    {
//        //        string sessionJson = JsonSerializer.Serialize(session);
//        //        await _localStorage.SetItemAsync("supabase_access_token", session.AccessToken);
//        //        await _localStorage.SetItemAsync("supabase_session", sessionJson);


//        //        Console.WriteLine("User logged in: " + session.User.Email);
//        //        return session?.User;

//        //    }
//        //    return null;


//        //}

//        // 🔹 Login and store session
//        public async Task<User?> LoginAsync(string email, string password)
//        {
//            var session = await _client.Auth.SignIn(email, password);

//            if (session?.User != null)
//            {
//                await _sessionStorage.SetAsync("supabase_session", session);

//                return session.User;
//            }
//            return null;
//        }





//        // ✅ Logout
//        public async Task LogoutAsync()
//        {
//            await _client.Auth.SignOut();
//            await ClearPersistedSessionAsync();
//        }

//        public async Task<bool> CreateProfileAsync(UserProfile profile)
//        {
//            try
//            {
//                var response = await _client.From<UserProfile>().Insert(profile);
//                Console.WriteLine($"DEBUG: Profile created with ID {profile.Id}");
//                return response.Models?.Count > 0;
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"ERROR creating profile: {ex.Message}");
//                throw;
//            }
//        }


//        // ✅ Get current user (async safe)
//        //public async Task<User?> GetCurrentUserAsync()
//        //{
//        //    if (_jsRuntime is not IJSInProcessRuntime)
//        //        return null;

//        //    if (_supabase.Auth.CurrentSession != null)
//        //        return _supabase.Auth.CurrentUser;

//        //    await RestoreSessionAsync();

//        //    return _supabase.Auth.CurrentUser;
//        //}

//        public async Task<User?> GetCurrentUserAsync()
//        {
//            try
//            {
//                // Check if there's an active session
//                var session = _client.Auth.CurrentSession;
//                if (session != null && session.User != null)
//                    return session.User;

//                // Try refreshing the session (if you’ve persisted one manually)
//                var user = _client.Auth.CurrentUser;
//                return user;
//            }
//            catch
//            {
//                return null;
//            }
//        }

//        //public async Task RestoreSupabaseSessionAsync()
//        //{
//        //    //var storedSessionJson = await _localStorage.GetItemAsStringAsync("supabase_session");
//        //    var json = await _localStorage.GetItemAsync<string>("supabase_session");

//        //    if (!string.IsNullOrEmpty(json))
//        //    {
//        //        var session = JsonSerializer.Deserialize<Session>(json);
//        //        if (session != null)
//        //        {
//        //            await _client.Auth.SetSession(session.AccessToken, session.RefreshToken,
//        //            true);  // Supabase v1 restore session
//        //            Console.WriteLine("🔄 Session restored successfully!");
//        //        }
//        //        else
//        //            Console.WriteLine("⚠ Session JSON exists but could not be deserialized.");
//        //    }
//        //    else
//        //        Console.WriteLine("⚠ No session found in LocalStorage.");
//        //}

//        // 🔹 Restore session in Blazor Server
//        public async Task RestoreSupabaseSessionAsync()
//        {
//            var result = await _sessionStorage.GetAsync<Session>("supabase_session");

//            if (result.Success && result.Value != null)
//            {
//                var session = result.Value;

//                await _client.Auth.SetSession(
//                    session.AccessToken,
//                    session.RefreshToken,
//                    true
//                );
//            }
//        }




//        // ✅ Get current user (sync)
//        public User? GetCurrentUser()
//        {
//            return _client.Auth.CurrentUser;
//        }

//        // ✅ Fetch user profile from DB
//        public async Task<UserProfile?> GetProfileAsync(String userId)
//        {
//            try
//            {
//                var response = await _client
//                .From<UserProfile>()
//                .Where(p => p.Id == userId)
//                .Single();

//                return response;

//            }
//            catch (Exception)
//            {
//                return null;
//            }



//        }

//        //public async Task<UserProfile?> GetProfileAsync(String userId)
//        //{
//        //    try
//        //    {
//        //        var response = await _supabase
//        //            .From<UserProfile>()
//        //            .Where(p => p.Id == userId)  // ✅ Compare string to string
//        //            .Single();
//        //        return null;
//        //    }   
//        //    catch (Exception ex)
//        //    {
//        //        Console.WriteLine($"Error fetching profile: {ex.Message}");
//        //        return null;
//        //    }
//        //}

//        // ✅ Update profile in DB
//        public async Task<bool> UpdateProfileAsync(UserProfile profile)
//        {
//            try
//            {
//                var result = await _client
//                    .From<UserProfile>()
//                    .Where(p => p.Id == profile.Id)
//                    .Update(profile);

//                return result.Models?.Count > 0;

//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Update error: {ex.Message}");
//                return false;
//            }
//        }

//        // ✅ Request password reset
//        public async Task RequestPasswordResetAsync(string email)
//        {
//            var baseUrl = _config["AppSettings:BaseUrl"];
//            var redirectUrl = $"{baseUrl}/update-password";

//            var options = new ResetPasswordForEmailOptions(email)
//            {
//                RedirectTo = redirectUrl
//            };

//            await _client.Auth.ResetPasswordForEmail(options);

//        }

//        public async Task<bool> ResendVerificationEmailAsync(string email)
//        {
//            try
//            {
//                await _client.Auth.SendMagicLink(email);
//                return true;
//            }
//            catch (Exception ex)
//            {
//                throw new Exception($"Failed to resend verification email: {ex.Message}");
//                return false;
//            }

//        }


//        // ✅ Update user password
//        public async Task UpdateUserPasswordAsync(string newPassword)
//        {
//            var user = await _client.Auth.Update(new UserAttributes
//            {
//                Password = newPassword
//            });

//            if (user == null)
//                throw new Exception("Failed to update password.");
//        }

//        // ✅ Update user metadata
//        public async Task UpdateUserMetadataAsync(Dictionary<string, object> metadata)
//        {
//            var user = await _client.Auth.Update(new UserAttributes
//            {
//                Data = metadata
//            });

//            if (user == null)
//                throw new Exception("Failed to update metadata.");
//        }

//        // ✅ Upload avatar and update metadata
//        public async Task<string> UploadAvatarAsync(Guid userId, Stream fileStream, string fileName)
//        {
//            var extension = Path.GetExtension(fileName).ToLowerInvariant();
//            var allowedExtensions = new HashSet<string> { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg" };

//            if (!allowedExtensions.Contains(extension))
//                throw new InvalidOperationException("Invalid file type. Only image files are allowed.");

//            const int maxFileSize = 5 * 1024 * 1024;
//            if (fileStream.Length > maxFileSize)
//                throw new InvalidOperationException("File too large. Maximum allowed size is 5 MB.");

//            using var ms = new MemoryStream();
//            await fileStream.CopyToAsync(ms);
//            var fileBytes = ms.ToArray();

//            var path = $"{userId}/{fileName}";
//            var storage = _client.Storage.From("avatars");

//            string contentType = GetContentType(fileName);

//            await storage.Upload(fileBytes, path, new Supabase.Storage.FileOptions
//            {
//                Upsert = true,
//                ContentType = contentType
//            });

//            var publicUrl = storage.GetPublicUrl(path);

//            var updates = new Dictionary<string, object>
//            {
//                { "avatar_url", publicUrl }
//            };

//            await UpdateUserMetadataAsync(updates);

//            return publicUrl;
//        }

//        // ✅ Upload cover and update metadata
//        public async Task<string> UploadCoverAsync(Guid userId, Stream fileStream, string fileName)
//        {
//            var extension = Path.GetExtension(fileName).ToLowerInvariant();
//            var allowedExtensions = new HashSet<string> { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg" };

//            if (!allowedExtensions.Contains(extension))
//                throw new InvalidOperationException("Invalid file type. Only image files are allowed.");

//            const int maxFileSize = 5 * 1024 * 1024; // 5 MB
//            if (fileStream.Length > maxFileSize)
//                throw new InvalidOperationException("File too large. Maximum allowed size is 5 MB.");

//            using var ms = new MemoryStream();
//            await fileStream.CopyToAsync(ms);
//            var fileBytes = ms.ToArray();

//            var path = $"{userId}/{fileName}";
//            var storage = _client.Storage.From("blog-covers"); // 👈 separate bucket for cover images

//            string contentType = GetContentType(fileName);

//            await storage.Upload(fileBytes, path, new Supabase.Storage.FileOptions
//            {
//                Upsert = true,
//                ContentType = contentType
//            });

//            var publicUrl = storage.GetPublicUrl(path);

//            var updates = new Dictionary<string, object>
//            {
//                { "cover_url", publicUrl }
//            };

//            await UpdateUserMetadataAsync(updates);

//            return publicUrl;
//        }


//        // MIME type helper
//        private string GetContentType(string fileName)
//        {
//            var extension = Path.GetExtension(fileName).ToLowerInvariant();

//            return extension switch
//            {
//                ".jpg" or ".jpeg" => "image/jpeg",
//                ".png" => "image/png",
//                ".gif" => "image/gif",
//                ".webp" => "image/webp",
//                ".svg" => "image/svg+xml",
//                _ => "application/octet-stream"
//            };
//        }

//        // 🔹 Session persistence (Blazored.LocalStorage instead of File)
//        private async Task PersistSessionAsync(Session session)
//        {
//            try
//            {
//                var json = System.Text.Json.JsonSerializer.Serialize(session);
//                await _localStorage.SetItemAsStringAsync(SessionKey, json);
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Persist session error: {ex.Message}");
//            }

//        }

//        public async Task<bool> SetSessionAsync(string accessToken, string refreshToken)
//        {
//            try
//            {
//                await _client.Auth.SetSession(accessToken, refreshToken);
//                return true;
//            }
//            catch
//            {
//                return false;
//            }
//        }




//        private async Task ClearPersistedSessionAsync()
//        {
//            await _localStorage.RemoveItemAsync(SessionKey);
//        }
//    }
//}


using IdeaNest.Components.Models;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.Extensions.Configuration;
using Supabase;
using Supabase.Gotrue;
using Supabase.Interfaces;

namespace IdeaNest.Components.Services
{
    public class AuthService
    {
        private readonly Supabase.Client _client;
        private readonly ProtectedSessionStorage _sessionStorage;
        private readonly IConfiguration _config;

        private const string SessionKey = "supabase_session";
        public Supabase.Client Client => _client;

        public AuthService(
            Supabase.Client client,
            ProtectedSessionStorage sessionStorage,
            IConfiguration config)
        {
            _client = client;
            _sessionStorage = sessionStorage;
            _config = config;
        }

        // 🔹 Register User
        public async Task<Session?> RegisterAsync(string email, string password, string? fullName, string? userName)
        {
            var session = await _client.Auth.SignUp(email, password);

            if (session == null || session.User == null)
                throw new Exception("Signup returned null session.");

            await _sessionStorage.SetAsync(SessionKey, session);

            return session;
        }

        // 🔹 Login & Save Session
        public async Task<User?> LoginAsync(string email, string password)
        {
            var session = await _client.Auth.SignIn(email, password);

            if (session?.User != null)
            {
                await _sessionStorage.SetAsync(SessionKey, session);  // SAVE SESSION
                return session.User;
            }
            return null;
        }

        // 🔹 Restore Session (Blazor Server)
        public async Task RestoreSupabaseSessionAsync()
        {
            var result = await _sessionStorage.GetAsync<Session>(SessionKey);

            if (result.Success && result.Value != null)
            {
                var session = result.Value;

                await _client.Auth.SetSession(
                    session.AccessToken,
                    session.RefreshToken,
                    true
                );
            }
        }

        // 🔹 Logout
        public async Task LogoutAsync()
        {
            await _client.Auth.SignOut();
            await _sessionStorage.DeleteAsync(SessionKey); // CLEAR SESSION
        }

        // 🔹 Get Current User (async)
        public async Task<User?> GetCurrentUserAsync()
        {
            var session = _client.Auth.CurrentSession;
            if (session != null && session.User != null)
                return session.User;

            return _client.Auth.CurrentUser;
        }

        // 🔹 Profile Functions
        public async Task<bool> CreateProfileAsync(UserProfile profile)
        {
            var response = await _client.From<UserProfile>().Insert(profile);
            return response.Models?.Count > 0;
        }

        public async Task<UserProfile?> GetProfileAsync(string userId)
        {
            try
            {
                return await _client
                    .From<UserProfile>()
                    .Where(p => p.Id == userId)
                    .Single();
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> UpdateProfileAsync(UserProfile profile)
        {
            var result = await _client
                .From<UserProfile>()
                .Where(p => p.Id == profile.Id)
                .Update(profile);

            return result.Models?.Count > 0;
        }

        // 🔹 Update Password
        public async Task UpdateUserPasswordAsync(string newPassword)
        {
            var user = await _client.Auth.Update(new UserAttributes
            {
                Password = newPassword
            });

            if (user == null)
                throw new Exception("Failed to update password.");
        }

        // 🔹 Send Reset Password Email
        public async Task RequestPasswordResetAsync(string email)
        {
            var baseUrl = _config["AppSettings:BaseUrl"];
            var redirectUrl = $"{baseUrl}/update-password";

            var options = new ResetPasswordForEmailOptions(email)
            {
                RedirectTo = redirectUrl
            };

            await _client.Auth.ResetPasswordForEmail(options);
        }

        // 🔹 Upload Avatar
        public async Task<string> UploadAvatarAsync(Guid userId, Stream fileStream, string fileName)
        {
            return await UploadFileAsync(userId, fileStream, fileName, "avatars", "avatar_url");
        }

        // 🔹 Upload Cover Image
        public async Task<string> UploadCoverAsync(Guid userId, Stream fileStream, string fileName)
        {
            return await UploadFileAsync(userId, fileStream, fileName, "blog-covers", "cover_url");
        }

        // 🔹 Common upload method
        private async Task<string> UploadFileAsync(Guid userId, Stream fileStream, string fileName, string bucket, string metadataKey)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            var allowedExtensions = new HashSet<string> { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg" };

            if (!allowedExtensions.Contains(extension))
                throw new InvalidOperationException("Invalid file type.");

            const int maxFileSize = 5 * 1024 * 1024;
            if (fileStream.Length > maxFileSize)
                throw new InvalidOperationException("File too large.");

            using var ms = new MemoryStream();
            await fileStream.CopyToAsync(ms);
            var fileBytes = ms.ToArray();

            var storagePath = $"{userId}/{fileName}";
            var storage = _client.Storage.From(bucket);

            await storage.Upload(fileBytes, storagePath, new Supabase.Storage.FileOptions
            {
                Upsert = true,
                ContentType = GetContentType(fileName)
            });

            var publicUrl = storage.GetPublicUrl(storagePath);

            await UpdateUserMetadataAsync(new Dictionary<string, object>
            {
                { metadataKey, publicUrl }
            });

            return publicUrl;
        }

        // 🔹 Update metadata
        public async Task UpdateUserMetadataAsync(Dictionary<string, object> metadata)
        {
            var user = await _client.Auth.Update(new UserAttributes
            {
                Data = metadata
            });

            if (user == null)
                throw new Exception("Failed to update user metadata.");
        }

        // 🔹 MIME Type helper
        private string GetContentType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                ".svg" => "image/svg+xml",
                _ => "application/octet-stream"
            };
        }


        // 🔹 Manually set session (optional)
        public async Task<bool> SetSessionAsync(string accessToken, string refreshToken)
        {
            try
            {
                await _client.Auth.SetSession(accessToken, refreshToken);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // 🔹 Resend verification email
        public async Task<bool> ResendVerificationEmailAsync(string email)
        {
            try
            {
                await _client.Auth.SendMagicLink(email);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task InitializeSupabaseSessionAsync()
        {
            var result = await _sessionStorage.GetAsync<Session>(SessionKey);

            if (result.Success && result.Value != null)
            {
                var session = result.Value;

                try
                {
                    // Restore Supabase session
                    await _client.Auth.SetSession(
                        session.AccessToken,
                        session.RefreshToken,
                        true
                    );
                }
                catch
                {
                    await _sessionStorage.DeleteAsync(SessionKey);
                }
            }
        }









    }
}

