using IdeaNest.Components.Models;
using Supabase;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace IdeaNest.Components.Services
{
    public class NotificationService
    {
        private readonly Client _supabase;

        public NotificationService(Client supabase)
        {
            _supabase = supabase;
        }

        public async Task<NotificationPreferences?> GetPreferencesAsync(Guid userId)
        {
            var response = await _supabase
                .From<NotificationPreferences>()
                .Where(p => p.UserId == userId)
                .Get();

            return response.Models.FirstOrDefault();
        }

        public async Task<bool> SavePreferencesAsync(NotificationPreferences prefs)
        {
            try
            {
                await _supabase.From<NotificationPreferences>().Upsert(prefs);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
