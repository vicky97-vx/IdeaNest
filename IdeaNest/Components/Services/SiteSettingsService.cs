using IdeaNest.Data;
using IdeaNest.Components.Models;
using Microsoft.EntityFrameworkCore;

namespace IdeaNest.Components.Services
{
    public class SiteSettingsService
    {
        private readonly ApplicationDbContext _context;

        public SiteSettingsService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<SiteSettings> GetSettingsAsync()
        {
            var settings = await _context.SiteSettings.FirstOrDefaultAsync();
            if (settings == null)
            {
                settings = new SiteSettings
                {
                    Title = "IdeaNest",
                    Description = "Your creative blog platform"   
                };
                _context.SiteSettings.Add(settings);
                await _context.SaveChangesAsync();
            }
            return settings;
        }

        public async Task UpdateSettingsAsync(SiteSettings settings)
        {
            var existing = await _context.SiteSettings.FirstOrDefaultAsync();
            if (existing == null)
            {
                _context.SiteSettings.Add(settings);
            }
            else
            {
                existing.Title = settings.Title;
                existing.Description = settings.Description;
            }
            await _context.SaveChangesAsync();
        }
    }
}
