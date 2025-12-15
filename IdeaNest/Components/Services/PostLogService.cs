using Supabase;
using System;
using System.Threading.Tasks;
using IdeaNest.Components.Models;


namespace IdeaNest.Components.Services
{
    public class PostLogService
    {
        private readonly Client _client;

        public PostLogService(Client client)
        {
            _client = client;
        }

        public async Task AddLogAsync(Guid postId, string action, string? details = null)
        {
            var log = new ScheduledPostLog
            {
                PostId = postId,
                Action = action,
                Details = details,
                Timestamp = DateTime.UtcNow
            };

            await _client.From<ScheduledPostLog>().Insert(log);
        }
    }
}
