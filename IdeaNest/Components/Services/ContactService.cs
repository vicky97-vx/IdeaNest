using IdeaNest.Components.Models;
using Supabase;
using Supabase.Postgrest;
using Supabase.Postgrest.Responses;
using static Supabase.Postgrest.Constants;

namespace IdeaNest.Components.Services
{
    public class ContactService
    {
        private readonly Supabase.Client _client;

        public ContactService(Supabase.Client client)
        {
            _client = client;
        }

        // ✅ Add a new contact message
        public async Task<bool> AddMessageAsync(ContactMessage message)
        {
            message.Id = Guid.NewGuid().ToString();
            message.SubmittedOn = DateTime.UtcNow;
            message.IsRead = false;

            var response = await _client.From<ContactMessage>().Insert(message);
            return response.Models?.Any() == true ;
        }

        // ✅ Get all messages
        public async Task<List<ContactMessage>> GetAllMessagesAsync()
        {
            var response = await _client
                .From<ContactMessage>()
                .Order("submittedon", Supabase.Postgrest.Constants.Ordering.Descending)
                .Get();

            return response.Models ?? new List<ContactMessage>();
        }

        // ✅ Get unread messages
        public async Task<List<ContactMessage>> GetUnreadMessagesAsync()
        {
            var response = await _client
                .From<ContactMessage>()
                .Where(m => m.IsRead == false)
                .Order("submittedon", Ordering.Descending)
                .Get();

            return response.Models ?? new List<ContactMessage>();
        }

        // ✅ Mark message as read
        public async Task<bool> MarkAsReadAsync(string messageId)
        {
            var response = await _client
                .From<ContactMessage>()
                .Filter("id", Operator.Equals, messageId)
                .Get();

            var message = response.Models.FirstOrDefault();
            if (message == null) return false;

            message.IsRead = true;
            await _client.From<ContactMessage>().Update(message);

            return true;
        }

        public async Task<bool> MarkAsResolvedAsync(string messageId)
        {
            var response = await _client.From<ContactMessage>().Filter("id", Supabase.Postgrest.Constants.Operator.Equals, messageId).Get();
            var msg = response.Models.FirstOrDefault();
            if (msg == null) return false;
            msg.IsResolved = true;
            await _client.From<ContactMessage>().Update(msg);
            return true;
        }

        // ✅ Delete message
        public async Task<bool> DeleteMessageAsync(string messageId)
        {
            var response = await _client
                .From<ContactMessage>()
                .Filter("id", Operator.Equals, messageId)
                .Get();

            var message = response.Models.FirstOrDefault();
            if (message == null) return false;

            await _client.From<ContactMessage>().Delete(message);
            return true;
        }

        // ✅ Count unread messages (for admin notifications)
        public async  Task<int> GetUnreadCountAsync()
        {
            var response = await _client
                .From<ContactMessage>()
                .Where(m => m.IsRead == false)
                .Get();

            return response.Models.Count;
        }
    }
}