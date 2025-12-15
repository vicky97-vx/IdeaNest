//using IdeaNest.Models;
//using Supabase;
//using Supabase.Postgrest.Attributes;

//namespace IdeaNest.Services
//{
//    public class AnalyticsService
//    {
//        private readonly Supabase.Client _supabase;

//        public AnalyticsService(Supabase.Client supabase)
//        {
//            _supabase = supabase;
//        }

//        public async Task<List<PostAnalyticsDto>> GetPostAnalyticsAsync()
//        {
//            // ✅ Use Postgrest inside Supabase.Client
//            var posts = await _supabase.From<BlogPost>().Get();

//            var analytics = new List<PostAnalyticsView>();

//            foreach (var post in posts.Models)
//            {
//                var views = await _supabase.From<Views>()
//                    .Filter("post_id", Supabase.Postgrest.Constants.Operator.Equals, post.Id)
//                    .Get();

//                var comments = await _supabase.From<Comment>()
//                    .Filter("post_id", Supabase.Postgrest.Constants.Operator.Equals, post.Id)
//                    .Get();

//                var reactions = await _supabase.From<BlogReaction>()
//                    .Filter("post_id", Supabase.Postgrest.Constants.Operator.Equals, post.Id)
//                    .Get();

//                analytics.Add(new PostAnalyticsView
//                {
//                    PostId = post.Id,
//                    Title = post.Title,
//                    Views = views.Models.Count,
//                    Comments = comments.Models.Count,
//                    Reactions = reactions.Models.Count
//                });
//            }

//            return analytics.OrderByDescending(a => a.Views).ToList();
//        }
//    }
//}

using IdeaNest.Components.Models;
using Supabase;

namespace IdeaNest.Components.Services
{
    public class AnalyticsService
    {
        private readonly Client _supabase;

        public AnalyticsService(Client supabase)
        {
            _supabase = supabase;
        }

        public async Task<List<PostAnalyticsDto>> GetPostAnalyticsAsync()
        {
            var result = await _supabase.From<PostAnalyticsView>().Get();

            var analytics = result.Models.Select(post =>
            {
                Guid.TryParse(post.PostId, out var guidId); // safe conversion

                return new PostAnalyticsDto
                {
                    PostId = guidId,
                    Title = post.Title,
                    Views = post.Views,
                    Comments = post.Comments,
                    Reactions = post.Reactions
                };
            }).ToList();

            return analytics.OrderByDescending(a => a.Views).ToList();
        }
    }
}