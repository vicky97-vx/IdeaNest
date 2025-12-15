using System.Text.Json;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Http;


namespace IdeaNest.Components.Services
{
    public class SessionService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string SessionKey = "app_session";

        public SessionService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public class SessionData
        {
            public string UserId { get; set; } = string.Empty; 
            public string Email { get; set; } = string.Empty;
            public string ThemePreference { get; set; } = "light"; // default
        }

        // ✅ Save session to local storage
        public async Task SaveSessionAsync(SessionData session)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(session);
            _httpContextAccessor.HttpContext?.Session.SetString(SessionKey, json);

        }

        // ✅ Load session from local storage
        public async Task<SessionData?> GetSessionAsync()
        {
            var json = _httpContextAccessor.HttpContext?.Session.GetString(SessionKey);
            return string.IsNullOrEmpty(json) ? null : System.Text.Json.JsonSerializer.Deserialize<SessionData>(json);
        }

        // ✅ Clear session (on logout)
        public async Task ClearSessionAsync()
        {
            _httpContextAccessor.HttpContext?.Session.Remove(SessionKey);
        }
    }
}
