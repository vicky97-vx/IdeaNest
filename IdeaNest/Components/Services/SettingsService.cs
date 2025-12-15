using IdeaNest.Components.Models;
using Supabase;
using MudBlazor;

namespace IdeaNest.Components.Services
{
    public class SettingsService
    {
        private readonly Client _client;
        private readonly ISnackbar _snackbar;

        public SettingsService(Client client, ISnackbar snackbar)
        {
            _client = client;
            _snackbar = snackbar;
        }

        public async Task<BlogSettings?> GetSettingsAsync()
        {
            try
            {
                var response = await _client
                .From<BlogSettings>()
                .Select("*")
                .Single();

                return response ?? null;

            }
            catch (Exception ex)
            {
                _snackbar.Add($"⚠️ Failed to load settings: {ex.Message}", Severity.Error);
                return null;
            }


        }

        public async Task<bool> SaveSettingsAsync(BlogSettings settings)
        {
            try
            {
                if (settings.Id == Guid.Empty)
                    settings.Id = Guid.NewGuid();

                settings.UpdatedAt = DateTime.UtcNow;

                var response = await _client
                .From<BlogSettings>()
                .Upsert(settings);

                return response.Models.Count > 0;

                _snackbar.Add("✅ Settings saved successfully!", Severity.Success);
                return true;

            }
            catch (Exception ex)
            {
                _snackbar.Add($"⚠️ Error saving settings: {ex.Message}", Severity.Error);
                return false;
            }
        }
    }
}
