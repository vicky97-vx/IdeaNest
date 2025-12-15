using IdeaNest.Components.Models;
using Supabase;
using Supabase.Postgrest;
using Supabase.Postgrest.Responses;
using System.Text.Json;
using Supabase.Realtime;
using Supabase.Postgrest.Models;
using static Supabase.Postgrest.Constants;

namespace IdeaNest.Components.Services
{
    public class CommentService
    {
        private readonly Supabase.Client _client;
        private RealtimeChannel? _commentChannel;


        public CommentService(Supabase.Client client)
        {
            _client = client;
        }

        // ✅ Add comment
        public async Task<Comment> AddCommentAsync(Guid postId,  string userId, string author ,string content, Guid? parentId = null, bool autoApprove = true)
        {
            var comment = new Comment
            {
                Id = Guid.NewGuid(),
                PostId = postId,
                UserId = userId,
                Author = author,
                Content = content,
                CreatedOn = DateTime.UtcNow,
                ParentCommentId = parentId,
                Status = autoApprove ? "approved" : "pending", // new comments go pending for moderation
                IsDeleted = false,
                IsFlagged = false,
                
            };

            var response = await _client.From<Comment>().Insert(comment);
            return response.Models.First();
        }


        // ✅ Add a reply (wrapper for AddCommentAsync)
        public async Task<Comment> AddReplyAsync(Guid postId, Guid parentCommentId, string userId,string author, string content)
        {
            return await AddCommentAsync(postId, userId,author, content, parentCommentId);
        }

        // ✅ Get comments with replies
        public async Task<List<Comment>> GetCommentsWithRepliesAsync(Guid postId)
        {
            var response = await _client
                .From<Comment>()
                .Where(c => c.PostId == postId && c.Status == "approved" && !c.IsDeleted)
                .Order("created_on", Ordering.Descending)
                .Get();

            var comments = response.Models ?? new List<Comment>();

            // Build tree structure
            var lookup = comments.ToLookup(c => c.ParentCommentId);
            foreach (var c in comments)
                c.Replies = lookup[c.Id].OrderBy(r => r.CreatedOn).ToList();

            return comments.Where(c => c.ParentCommentId == null).OrderByDescending(c => c.CreatedOn).ToList();
        }

        // ✅ Count all comments
        public async Task<int> CountCommentsAsync()
        {
            var response = await _client
                .From<Comment>()
                .Select("id")
                .Get();
            return response.Models.Count;
        }

        // ✅ Count posts
        public async Task<int> CountPostsAsync()
        {
            var response = await _client.From<BlogPost>().Get();
            return response.Models.Count;
        }

        public async Task<List<Comment>> GetRecentCommentsAsync(int limit = 5)
        {
            var response = await _client
                .From<Comment>()
                .Order(c => c.CreatedOn, Ordering.Descending)
                .Limit(limit)
                .Get();

            return response.Models ?? new List<Comment>();
        }


        // ✅ Get pending comments (for moderation)
        public async Task<List<Comment>> GetPendingCommentsAsync()
        {
            var response = await _client
                .From<Comment>()
                .Where(c => c.Status == "pending")
                .Order("created_on", Ordering.Descending)
                .Get();

            return response.Models;
        }

        // ✅ Count pending comments
        public async Task<int> GetPendingCommentCountAsync()
        {
            var response = await _client
                .From<Comment>()
                .Where(c => c.Status == "pending")
                .Order("created_on", Ordering.Descending)
                .Get();

            return response.Models.Count;
        }

        // ✅ Approve comment
        public async Task<bool> ApproveCommentAsync(Guid commentId)
        {
            var response = await _client.From<Comment>()
                .Filter("id", Operator.Equals, commentId)
                .Get();

            var comment = response.Models.FirstOrDefault();
            if (comment == null) return false;

            comment.Status = "approved";
            await _client.From<Comment>().Update(comment);

            return true;
        }

        // ✅ Reject comment (delete or mark rejected)
        public async Task<bool> RejectCommentAsync(Guid commentId)
        {
            var response = await _client.From<Comment>()
                .Filter("id", Operator.Equals, commentId)
                .Get();

            var comment = response.Models.FirstOrDefault();
            if (comment == null) return false;

            comment.Status = "rejected";
            await _client.From<Comment>().Update(comment);

            return true;

        }

        public async Task<List<Comment>> GetAllCommentsAsync()
        {
            var response = await _client.From<Comment>().Get();
            return response.Models;
        }


        public async Task<bool> FlagCommentAsync(Guid commentId, bool flag = true)
        {
            var response = await _client.From<Comment>()
                .Filter("id", Operator.Equals, commentId)
                .Get();

            var comment = response.Models.FirstOrDefault();
            if (comment == null) return false;

            comment.IsFlagged = flag;
            await _client.From<Comment>().Update(comment);
            return true;
        }

        public async Task UpdateCommentAsync(Comment comment)
        {
            await _client.From<Comment>().Update(comment);
        }

        public async Task<bool> DeleteCommentAsync(Guid commentId)
        {
            var response = await _client.From<Comment>()
                .Filter("id", Operator.Equals, commentId)
                .Get();

            var comment = response.Models.FirstOrDefault();
            if (comment == null) return false;

            comment.IsDeleted = true;
            await _client.From<Comment>().Update(comment);

            return true;
        }

        public async Task<int> CountCommentsByStatusAsync(string status)
        {
            var response = await _client
                .From<Comment>()
                .Filter("Status", Supabase.Postgrest.Constants.Operator.Equals, status)
                .Select("id")
                .Get();
            return response.Models.Count;
        }

        public async Task<List<Comment>> GetCommentsByStatusAsync(string status)
        {
            var response = await _client
                .From<Comment>()
                .Where(c => c.Status == status && !c.IsDeleted)
                .Order("created_on", Ordering.Descending)
                .Get();

            return response.Models ?? new List<Comment>();
        }

        public async Task<List<Comment>> GetCommentsForPostAsync(Guid postId)
        {
            var response = await _client
                .From<Comment>()
                .Select("*, replies(*)")
                .Filter("post_id", Supabase.Postgrest.Constants.Operator.Equals, postId)
                .Order("created_on", Supabase.Postgrest.Constants.Ordering.Descending)
                .Get();

            return response.Models ?? new List<Comment>();
        }


        public async Task<List<Comment>> GetActiveCommentsAsync()
        {
            var response = await _client
                .From<Comment>()
                .Where(c => c.IsDeleted == false)
                .Order("created_on", Ordering.Descending)
                .Get();

            return response.Models ?? new List<Comment>();
        }

        public async Task<List<Comment>> GetCommentsByPostIdAsync(Guid postId)
        {
            var response = await _client
                .From<Comment>()
                .Filter("post_id", Supabase.Postgrest.Constants.Operator.Equals, postId)
                .Order("created_on", Ordering.Descending)
                .Get();

            return response.Models ?? new List<Comment>();
        }

        

        public async Task<List<AnalyticsPoint>> GetWeeklyCommentDataAsync()
        {
            var response = await _client
                .Rpc("get_weekly_comments", new { });

            var results = new List<AnalyticsPoint>();
            if (response?.Content != null)
            {
                try
                {
                    using var Doc = JsonDocument.Parse(response.Content);
                    foreach (var element in Doc.RootElement.EnumerateArray())
                    {
                        results.Add(new AnalyticsPoint
                        {
                            Date = element.GetProperty("date").GetDateTime(),
                            Count = element.GetProperty("count").GetInt32()
                        });
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error parsing analytics data: {ex.Message}");
                }
            }

            return results;
        }




    }
}