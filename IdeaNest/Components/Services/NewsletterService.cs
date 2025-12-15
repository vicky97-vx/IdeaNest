//using Supabase;
//using Supabase.Postgrest;
//using Supabase.Postgrest.Responses;
//using static Supabase.Postgrest.Constants;
//using IdeaNest.Models;

//namespace IdeaNest.Services
//{
//    public class NewsletterService
//    {
//        private readonly Supabase.Client _client;
//        private readonly EmailService _emailService;

//        public NewsletterService(Supabase.Client client, EmailService emailService)
//        {
//            _client = client;
//            _emailService = emailService;
//        }

//        // ✅ Subscribe user
//        public async Task<bool> GetAllSubscribersAsync(string email)
//        {
//            try
//            {
//                email = email.Trim().ToLower();

//                // Check if already subscribed
//                var existing = await _client.From<NewsletterSubscriber>()
//                    .Filter("email", Operator.Equals, email)
//                    .Get();

//                if (existing.Models.Any())
//                {
//                    var subscriber = existing.Models.First();
//                    if (!subscriber.IsActive)
//                    {
//                        subscriber.IsActive = true;
//                        await _client.From<NewsletterSubscriber>().Update(subscriber);
//                    }
//                    return true;
//                }

//                var newSub = new NewsletterSubscriber
//                {
//                    Email = email,
//                    SubscribedOn = DateTime.UtcNow,
//                    IsActive = true
//                };

//                await _client.From<NewsletterSubscriber>().Insert(newSub);
//                return true;
//            }
//            catch
//            {
//                return false;
//            }
//        }

//        // ✅ Unsubscribe user
//        public async Task<bool> UnsubscribeAsync(string email)
//        {
//            var response = await _client
//                .From<NewsletterSubscriber>()
//                .Filter("email", Operator.Equals, email)
//                .Get();

//            var subscriber = response.Models.FirstOrDefault();
//            if (subscriber == null) return false;

//            subscriber.IsActive = false;
//            await _client.From<NewsletterSubscriber>().Update(subscriber);

//            return true;
//        }

//        // ✅ Get all active subscribers (for admin)
//        public async Task<List<NewsletterSubscriber>> GetSubscribersByEmailAsync(string email)
//        {
//            var response = await _client
//                .From<NewsletterSubscriber>()
//                .Where(s => s.IsActive)
//                .Order("subscribed_on", Ordering.Descending)
//                .Get();

//            return response.Models;
//        }

//        public async Task<bool> SendNewsletterToAllAsync(string message)
//        {
//            var subscribers = await GetAllSubscribersAsync();

//            if (subscribers == null || subscribers.Count == 0)
//                return false;

//            bool allSent = true;
//            string subject = "Latest from IdeaNest!";

//            foreach (var sub in subscribers)
//            {
//                string html = $@"
//                    <div style='font-family:Arial,sans-serif;padding:20px'>
//                        <h2> IdeaNest Newsletter</h2>
//                        <p>{message}</p>
//                        <hr/>
//                        <small>You’re receiving this because you subscribed to IdeaNest updates.</small>
//                    </div>";

//                bool sent = await _emailService.SendEmailAsync(sub.Email, subject, html);
//                if (!sent)
//                    allSent = false;
//            }

//            return allSent;
//        }

//    }
//}


using Supabase;
using Supabase.Postgrest;
using static Supabase.Postgrest.Constants;
using IdeaNest.Components.Models;

namespace IdeaNest.Components.Services
{
    public class NewsletterService
    {
        private readonly Supabase.Client _client;
        private readonly EmailService _emailService;

        public NewsletterService(Supabase.Client client, EmailService emailService)
        {
            _client = client;
            _emailService = emailService;
        }

        // ✅ Subscribe user
        public async Task<bool> SubscribersAsync(string email)
        {
            try
            {
                email = email.Trim().ToLower();

                // Check if already subscribed
                var existing = await _client
                    .From<NewsletterSubscriber>()
                    .Filter("email", Operator.Equals, email)
                    .Get();

                if (existing.Models.Any())
                {
                    var subscriber = existing.Models.First();
                    if (!subscriber.IsActive)
                    {
                        subscriber.IsActive = true;
                        await _client.From<NewsletterSubscriber>().Update(subscriber);
                    }
                    return true;
                }

                var newSub = new NewsletterSubscriber
                {
                    Email = email,
                    SubscribedOn = DateTime.UtcNow,
                    IsActive = true
                };

                await _client.From<NewsletterSubscriber>().Insert(newSub);
                //string html = _emailService.GetWelcomeEmailTemplate(email);
                //await _emailService.SendEmailAsync(email, "Welcome to IdeaNest Newsletter!", html);

                return true;
            }
            catch
            {
                return false;
            }
        }

        // ✅ Unsubscribe user
        public async Task<bool> UnsubscribeAsync(string email)
        {
            var response = await _client
                .From<NewsletterSubscriber>()
                .Filter("email", Operator.Equals, email)
                .Get();

            var subscriber = response.Models.FirstOrDefault();
            if (subscriber == null) return false;

            subscriber.IsActive = false;
            await _client.From<NewsletterSubscriber>().Update(subscriber);

            return true;
        }

        // ✅ Get a subscriber by email
        public async Task<NewsletterSubscriber?> GetSubscribersByEmailAsync(string email)
        {
            var response = await _client
                .From<NewsletterSubscriber>()
                .Filter("email", Operator.Equals, email)
                .Get();

            return response.Models.FirstOrDefault();
        }

        // ✅ Get all active subscribers (for admin)
        public async Task<List<NewsletterSubscriber>> GetAllSubscribersAsync()
        {
            var response = await _client
                .From<NewsletterSubscriber>()
                .Filter("is_active", Operator.Equals, true)
                .Order("subscribed_on", Ordering.Descending)
                .Get();

            return response.Models ?? new List<NewsletterSubscriber>();
        }

        // ✅ Send newsletter to all subscribers
        public async Task<bool> SendNewsletterToAllAsync(string message)
        {
            var subscribers = await GetAllSubscribersAsync(); // FIXED

            if (subscribers == null || subscribers.Count == 0)
                return false;

            bool allSent = true;
            string subject = "Latest from IdeaNest!";

            foreach (var sub in subscribers)
            {
                string html = $@"
                    <div style='font-family:Arial,sans-serif;padding:20px'>
                        <h2> IdeaNest Newsletter</h2>
                        <p>{message}</p>
                        <hr/>
                        <small>You’re receiving this because you subscribed to IdeaNest updates.</small>
                    </div>";

                bool sent = await _emailService.SendNewsletterEmailAsync(sub.Email);
                if (!sent)
                    allSent = false;
            }

            return allSent;
        }

        // NewsletterService.cs (inside the NewsletterService class)
        public async Task<bool> RemoveSubscriberAsync(Guid id)
        {
            try
            {
                // Delete by id (Supabase v1.1.1 Delete() returns Task)
                await _client
                    .From<NewsletterSubscriber>()
                    .Where(n => n.Id == id)
                    .Delete();

                // If no exception thrown, assume success
                return true;
            }
            catch (Exception ex)
            {
                // Optional: log ex.Message
                return false;
            }
        }

    }
}