using MudBlazor;
using IdeaNest.Components.Models;
using IdeaNest.Components.Services;



namespace IdeaNest.Components.Services
{
    public class ThemeService
    {
        private readonly Supabase.Client _client;
        private bool _isDarkMode;
        public bool IsDarkMode => _isDarkMode;
        private readonly SessionService _sessionService;
        private readonly MudTheme _lightBase;
        private readonly MudTheme _darkBase;

        public ThemeService(Supabase.Client client, SessionService sessionService)
        {
            _client = client;
            _sessionService = sessionService;

            _lightBase = new MudTheme
            {
                PaletteLight = new PaletteLight()
                {
                    Primary = Colors.Blue.Default,
                    Secondary = Colors.Purple.Default,
                    Background = "#F5F5F5",
                    Surface = "#FFFFFF",
                    AppbarBackground = Colors.Blue.Default,
                    AppbarText = "#FFFFFF",
                    DrawerBackground = "#FFFFFF",
                    DrawerText = "rgba(0,0,0,0.7)",
                    TextPrimary = "#000000",
                    TextSecondary = "rgba(0,0,0,0.6)",
                    ActionDefault = "#6200EE",
                    Divider = "rgba(0,0,0,0.12)"
                },

                LayoutProperties = new LayoutProperties
                {
                    DrawerWidthLeft = "250px",
                    DrawerWidthRight = "300px",
                },
                Typography = new Typography
                {
                    Default = new DefaultTypography()
                    {
                        FontFamily = new[] { "Poppins", "Roboto", "Helvetica", "Arial", "sans-serif" }
                    }
                }
            };

            _darkBase = new MudTheme
            {
                PaletteDark = new PaletteDark()
                {
                    Primary = Colors.Blue.Lighten2,
                    Secondary = Colors.Purple.Lighten2,
                    Background = "#0F1115",
                    Surface = "#181A1F",
                    AppbarBackground = "#22252A",
                    AppbarText = "#FFFFFF",
                    DrawerBackground = "#1E1E1E",
                    DrawerText = "rgba(255,255,255,0.7)",
                    TextPrimary = "#EAEAEA",
                    TextSecondary = "rgba(255,255,255,0.7)",
                    ActionDefault = "#BB86FC",
                    Divider = "rgba(255,255,255,0.12)"
                },
                LayoutProperties = new LayoutProperties
                {
                    DrawerWidthLeft = "250px",
                    DrawerWidthRight = "300px",
                },
                Typography = new Typography
                {
                    Default = new DefaultTypography()
                    {
                        FontFamily = new[] { "Poppins", "Roboto", "Helvetica", "Arial", "sans-serif" }
                    }
                }
            };

        }

        public MudTheme CurrentTheme => _isDarkMode ? _darkBase : _lightBase;
        

        public event Action? OnThemeChanged;

        // ✅ Load from DB//
        public async Task LoadUserPreferenceAsync(string userId)
        {
            var session = await _sessionService.GetSessionAsync();
            if (session != null && !string.IsNullOrEmpty(session.ThemePreference))
            {
                _isDarkMode = session.ThemePreference == "dark";
                OnThemeChanged?.Invoke();
                return;
            }

            var response = await _client
                .From<UserProfile>()
                .Where(x => x.Id == userId)
                .Single();

            _isDarkMode = response?.ThemePreference == "dark";
            OnThemeChanged?.Invoke();
        }

        // ✅ Toggle + Save
        public async Task ToggleThemeAsync(string userId)
        {
            _isDarkMode = !_isDarkMode;

            // Update DB
            var update = new UserProfile
            {
                Id = userId,
                ThemePreference = _isDarkMode ? "dark" : "light"
            };

            await _client.From<UserProfile>().Update(update);

            var session = await _sessionService.GetSessionAsync() ?? new SessionService.SessionData { UserId = userId };
            session.ThemePreference = _isDarkMode ? "dark" : "light";
            await _sessionService.SaveSessionAsync(session);

            OnThemeChanged?.Invoke();
        }

        // ✅ Apply directly (without DB)
        public Task ApplyThemeAsync(bool isDark)
        {
            _isDarkMode = isDark;
            Console.WriteLine($"🌗 Theme switched to: {(isDark ? "Dark" : "Light")}");
            OnThemeChanged?.Invoke();
            return Task.CompletedTask;
        }
    }
}