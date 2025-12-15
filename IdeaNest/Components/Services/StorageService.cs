////using Blazored.LocalStorage;
//using Blazored.SessionStorage;
//using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
//using MudBlazor;
//using Supabase;
//using Supabase.Gotrue;
//using Supabase.Storage;


//namespace IdeaNest.Components.Services
//{
//    public class StorageService
//    {
//        private readonly Supabase.Client _client;
//        //private readonly ILocalStorageService _localStorage;
//        private readonly AuthService _authService;
//        private readonly ProtectedSessionStorage _sessionStorage;

//        public StorageService(Supabase.Client client, AuthService authService)      // , ILocalStorageService localStorage
//        {
//            _client = client;
//            //_localStorage = localStorage;
//            _authService = authService;
//            _sessionStorage = sessionStorage;
//        }
//        //public async Task<string?> UploadCoverImageAsync(Stream fileStream, string fileName, string contentType)
//        //{
//        //    await _authService.RestoreSupabaseSessionAsync();
//        //    // 🔹 Ensure Supabase client is authenticated
//        //    var session = await _localStorage.GetItemAsync<Session>("supabase_session");
//        //    if (session != null)
//        //    {
//        //        _client.Auth.SetSession(
//        //            session.AccessToken,
//        //            session.RefreshToken,
//        //            true);  // IMPORTANT
//        //    }
//        //    else
//        //    {
//        //        throw new Exception("No session found in local storage. Cannot upload image.");
//        //    }

//        //    var bucket = _client.Storage.From("blog-covers");

//        //    // Ensure unique filename
//        //    var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";

//        //    using var ms = new MemoryStream();
//        //    await fileStream.CopyToAsync(ms);
//        //    var bytes = ms.ToArray();

//        //    await bucket.Upload(bytes, uniqueFileName, new Supabase.Storage.FileOptions
//        //    {
//        //        ContentType = contentType,
//        //        CacheControl = "3600",
//        //        Upsert = true
//        //    });

//        //    // Get public URL
//        //    return bucket.GetPublicUrl(uniqueFileName);

//        //}


//        public async Task<string?> UploadCoverImageAsync(Stream fileStream, string fileName, string contentType)
//        {
//            try
//            {
//                await _authService.RestoreSupabaseSessionAsync(); // Restore auth session

//                var bucket = _client.Storage.From("blog-covers");
//                var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";

//                using var ms = new MemoryStream();
//                await fileStream.CopyToAsync(ms);

//                await bucket.Upload(
//                    ms.ToArray(),
//                    uniqueFileName,
//                    new Supabase.Storage.FileOptions
//                    {
//                        ContentType = contentType,
//                        Upsert = true
//                    }
//                );

//                return bucket.GetPublicUrl(uniqueFileName); // Return uploaded file URL
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"ERROR uploading image: {ex.Message}");
//                throw; // ⚠ IMPORTANT – keeps UI working!
//            }
//        }


//    }
//}


using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Supabase;
using Supabase.Gotrue;
using Supabase.Storage;

namespace IdeaNest.Components.Services
{
    public class StorageService
    {
        private readonly Supabase.Client _client;
        private readonly AuthService _authService;
        private readonly ProtectedSessionStorage _sessionStorage;  // 👈 Correct

        // ⛔ PROBLEM: _sessionStorage was never injected!
        public StorageService(
            Supabase.Client client,
            AuthService authService,
            ProtectedSessionStorage sessionStorage)     // 👈 ADD THIS
        {
            _client = client;
            _authService = authService;
            _sessionStorage = sessionStorage;           // 👈 FIXED
        }

        public async Task<string?> UploadCoverImageAsync(Stream fileStream, string fileName, string contentType)
        {
            try
            {
                // 🔄 Restore Supabase session BEFORE uploading
                await _authService.RestoreSupabaseSessionAsync();

                var bucket = _client.Storage.From("blog-covers");
                var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";

                using var ms = new MemoryStream();
                await fileStream.CopyToAsync(ms);

                await bucket.Upload(
                    ms.ToArray(),
                    uniqueFileName,
                    new Supabase.Storage.FileOptions
                    {
                        ContentType = contentType,
                        Upsert = true  // overwrite same name
                    }
                );

                return bucket.GetPublicUrl(uniqueFileName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR uploading image: {ex.Message}");
                throw;  // keep UI working
            }
        }
    }
}
