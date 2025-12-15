//using Blazored.LocalStorage;
using IdeaNest.Components.Models;
using IdeaNest.Components.Services;
using MudBlazor;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using Supabase;
using Supabase.Gotrue;
using Supabase.Postgrest;
using Supabase.Postgrest.Responses;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Web;
using static MudBlazor.TimeSeriesChartSeries;
using static Supabase.Postgrest.Constants;


namespace IdeaNest.Components.Services
{
    public class PostService
    {
        private readonly Supabase.Client _client;
        private readonly HttpClient _http;
        private readonly string _restUrl;
        private readonly string _anonKey;
        private readonly ILogger<PostService> _logger;
        //private readonly ILocalStorageService _localStorage;


        public PostService(
            Supabase.Client client,
            HttpClient http,
            IConfiguration config,
            ILogger<PostService> logger
            )      //ILocalStorageService localStorage
        {
            _client = client;    // ✔ CORRECT
            _http = http;
            _restUrl = config["Supabase:Url"]?.TrimEnd('/') + "/rest/v1";
            _anonKey = config["Supabase:Key"];
            _logger = logger;
            ;      // _localStorage = localStorage
        }


        

        public async Task<bool> CreateBlog(BlogPost post, Guid categoryId)
        {
            var token = _client.Auth.CurrentSession?.AccessToken;

            if (string.IsNullOrWhiteSpace(token))
            {
                Console.WriteLine("⚠ No token found — User not logged in");
                return false;
            }

            var url = $"{_restUrl}/blogs";

            post.Id = Guid.NewGuid();
            post.CategoryId = categoryId;

            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            request.Headers.Add("apikey", _anonKey);

            // IMPORTANT
            request.Headers.Add("Prefer", "return=representation");
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            string[] tagsArray = post.Tags?.ToArray() ?? [];

            var body = new
            {
                id = post.Id,
                user_id = post.UserId,
                title = post.Title,
                content = post.Content,
                snippet = post.Snippet,
                author = post.Author,
                published_on = post.PublishedOn,
                cover_image_url = post.CoverImageUrl,
                status = post.Status,
                summary = post.Summary,
                created_on = post.CreatedOn,
                deleted = post.Deleted,
                viewed_at = post.ViewedAt,
                is_draft = post.IsDraft,
                is_published = post.IsPublished,
                meta_title = post.MetaTitle,
                meta_description = post.MetaDescription,
                category_id = post.CategoryId,
                tags = post.Tags?.ToArray(),
                moderator_note = post.ModeratorNote,
                
            };

            request.Content = new StringContent(
                JsonConvert.SerializeObject(body),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _http.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError($"❌ REST Insert Failed: {response.StatusCode}\n{error}");
                return false;
            }

            _logger.LogInformation("🚀 Blog created successfully!");
            return true;
        }




        // Get blogs with paging (simple, works without QueryOptions.Count)
        public async Task<PagedResult<BlogPost>> GetBlogs(int page, int pageSize)
        {
            
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 6;

            int start = (page - 1) * pageSize;
            int end = start + pageSize - 1;

            
            var pagedResponse = await _client
                .From<BlogPost>()
                .Select("*")
                .Order("published_on", Supabase.Postgrest.Constants.Ordering.Descending)
                .Range(start, end)
                .Get();

            var items = pagedResponse?.Models ?? new List<BlogPost>();

            // 2. Get total count (simple + always works)
            var countResponse = await _client
                .From<BlogPost>()
                .Select("id")
                .Get();

            int totalCount = countResponse.Count;
            int totalPages = (int)Math.Ceiling((double)totalCount / pageSize);


            // Fallback counting: simple (may be heavier) but works with all client versions
            //var allResp = await _client.From<BlogPost>().Get();
          
            return new PagedResult<BlogPost>
            {
                Items = items,
                TotalPages = totalPages,
                TotalItems = totalCount
            };
        }

        // Get a blog by ID (string id)
        public async Task<BlogPost?> GetBlogByIdAsync(Guid? id)
        {
            if (id == null || id == Guid.Empty)
                return null;

            try
            {
                var resp = await _client
                    .From<BlogPost>()
                    .Where(x => x.Id == id.Value)
                    .Get();

                return resp?.Models.FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogInformation($"Error fetching blog: {ex.Message}");
                return null;
            }
        }

        // Update blog
        public async Task<bool> UpdateBlogStatus(Guid id, string newStatus)
        {
            try
            {
                var postResp = await _client
                    .From<BlogPost>()
                    .Where(x => x.Id == id)
                    //.Set(x => x.Status, newStatus)
                    .Get();

                var post = postResp.Models.FirstOrDefault();

                if (post == null)
                    return false;

                post.Status = newStatus;
                post.IsPublished = newStatus.Equals("published", StringComparison.OrdinalIgnoreCase);

                var updateResp = await _client
                    .From<BlogPost>()
                    .Update(post);

                return updateResp?.Models?.Any() ?? false;
            }
            catch
            {
                return false;
            }
        }

        // Delete blog
        public async Task<bool> DeleteBlog(Guid id)
        {
            try
            {
                await _client
                    .From<BlogPost>()
                    .Where(p => p.Id == id)
                    .Delete();

                return true;
            }
            catch
            {
                return false;
            }
        }

        // Recent posts
        public async Task<List<BlogPost>> GetRecentPostsAsync(int limit = 5)
        {
            var resp = await _client
                .From<BlogPost>()
                .Order("created_on", Supabase.Postgrest.Constants.Ordering.Descending)
                .Limit(limit)
                .Get();

            return resp?.Models ?? new List<BlogPost>();
        }

        public async Task<(List<BlogPost> Posts, int Count)> GetPostsWithCountAsync()
        {
            try
            {
                var response = await _client
                    .From<BlogPost>()
                    .Get();

                var posts = response.Models?.ToList() ?? new List<BlogPost>();
                return (posts, posts.Count);
            }
            catch
            {
                return (new List<BlogPost>(), 0);
            }
        }


        public async Task<PagedResult<BlogPost>> GetPublishedPostsAsync(
            int page = 1,
            int pageSize = 10,
            string? search = null,
            string? category = null,
            string? tag = null)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            // Server-side: only status/deleted filters (widely supported)
            var baseQuery = _client
                .From<BlogPost>()
                .Filter("is_published", Operator.Equals, true)
                .Filter("status", Supabase.Postgrest.Constants.Operator.Equals, "published")
                .Filter("deleted", Supabase.Postgrest.Constants.Operator.Equals, false);

           
            var fetchCount = page * pageSize;
            var resp = await baseQuery
                .Order("published_on", Supabase.Postgrest.Constants.Ordering.Descending)
                .Limit(fetchCount)
                .Get();

            var allItems = resp?.Models ?? new List<BlogPost>();

            // Client-side filters (case-insensitive)
            IEnumerable<BlogPost> filtered = allItems;

            if (!string.IsNullOrWhiteSpace(search))
            {
                var kw = search.Trim().ToLowerInvariant();
                filtered = filtered.Where(p =>
                    (p.Title ?? "").ToLowerInvariant().Contains(kw) ||
                    (p.Snippet ?? "").ToLowerInvariant().Contains(kw) ||
                    (p.Content ?? "").ToLowerInvariant().Contains(kw));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                // Ensure BlogPost has Category property (string)
                if (Guid.TryParse(category, out Guid categoryGuid))
                {
                    filtered = filtered.Where(p => p.CategoryId == categoryGuid);
                }
            }

            if (!string.IsNullOrWhiteSpace(tag))
            {
                // Ensure BlogPost has Tags property (List<string>), otherwise this will skip
                filtered = filtered.Where(p => p.Tags != null && p.Tags.Any(t => string.Equals(t, tag, StringComparison.OrdinalIgnoreCase)));
            }

            var filteredList = filtered.ToList();
            var total = filteredList.Count;
            var pageItems = filteredList.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return new PagedResult<BlogPost>
            {
                Items = pageItems,
                TotalPages = (int)Math.Ceiling((double)total / pageSize)
            };
        }

        // Simple search helper (server-side search not guaranteed across versions)
        public async Task<List<BlogPost>> SearchPostsAsyncDb(string search, int limit = 100)
        {
            if (string.IsNullOrWhiteSpace(search))
                return new List<BlogPost>();

            try
            {
                var escaped = HttpUtility.UrlEncode($"%{search}%");
                var orFilter = $"or=(title.ilike.*{Uri.EscapeDataString($"%{search}%")}*,snippet.ilike.*{Uri.EscapeDataString($"%{search}%")}*,content.ilike.*{Uri.EscapeDataString($"%{search}%")}*)";

                var url = $"{_restUrl}/blogs?status=eq.published&deleted=eq.false&{orFilter}&order=published_on.desc&limit={limit}";

                using var req = new HttpRequestMessage(HttpMethod.Get, url);
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _anonKey);
                req.Headers.Add("apikey", _anonKey);
                req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                using var resp = await _http.SendAsync(req);
                resp.EnsureSuccessStatusCode();

                var json = await resp.Content.ReadAsStringAsync();

                // Deserialize into your BlogPost model
                var posts = JsonConvert.DeserializeObject<List<BlogPost>>(json) ?? new List<BlogPost>();
                return posts;
            }
            catch (Exception ex)
            {
                return new List<BlogPost>();
            }

        }

        // Count blogs (cheap helper)
        public async Task<int> CountPostsAsync()
        {
            var resp = await _client.From<BlogPost>().Select("id").Get();
            return resp?.Models?.Count ?? 0;
        }

        public async Task<List<BlogPost>> GetAllPostsAsync()
        {
            var response = await _client.From<BlogPost>().Get();
            return response.Models;
        }

        public async Task<List<BlogPost>> GetPendingBlogs()
        {
            var resp = await _client
                .From<BlogPost>()
                .Filter("status", Supabase.Postgrest.Constants.Operator.Equals, "pending")
                .Order("created_on", Supabase.Postgrest.Constants.Ordering.Descending)
                .Get();

            return resp?.Models ?? new List<BlogPost>();
        }

        public async Task<List<BlogPost>> GetPostsByTagAsync(string tag)
        {
            var response = await _client
                .From<BlogPost>()
                .Filter("tags", Supabase.Postgrest.Constants.Operator.Contains, tag)
                .Get();

            return response.Models;
        }

        public async Task<Dictionary<string, List<BlogPost>>> GetPostsGroupedByMonthAsync()
        {
            var response = await _client
                .From<BlogPost>()
                .Select("*")
                .Order("created_on", Supabase.Postgrest.Constants.Ordering.Descending)
                .Get();

            var posts = response.Models ?? new List<BlogPost>();

            return posts
                .GroupBy(p => p.CreatedOn.ToString("MMMM yyyy")) // Example: "October 2025"
                .ToDictionary(g => g.Key, g => g.ToList());
        }

        public async Task<List<BlogPost>> GetAllBlogs()
        {
            var response = await _client.From<BlogPost>().Get();
            return response.Models ?? new List<BlogPost>();
        }

        public async Task<bool> ApprovePostAsync(Guid postId)
        {
            var post = new BlogPost { Id = postId, Status = "Approved" };
            var result = await _client.From<BlogPost>().Update(post);
            return result.Models?.Count > 0;
        }

        public async Task<bool> RejectPostAsync(Guid postId, string reason)
        {
            var post = new BlogPost { Id = postId, Status = "Rejected", ModeratorNote = reason };
            var result = await _client.From<BlogPost>().Update(post);
            return result.Models?.Count > 0;
        }

        public async Task<List<BlogPost>> GetRelatedPostsAsync(Guid? categoryId, Guid currentPostId, int limit = 3)
        {
            try
            {
                if (categoryId == null || categoryId == Guid.Empty)
                    return new List<BlogPost>();

                var response = await _client
                    .From<BlogPost>()
                    .Where(p => p.CategoryId == categoryId && p.Id != currentPostId)
                    //.Order(x => x.CreatedOn, Supabase.Postgrest.Constants.Ordering.Descending)
                    .Limit(3)
                    .Get();

                return response.Models;

            }
            catch (Exception ex)
            {
                _logger.LogInformation($"⚠️ Error fetching related posts: {ex.Message}");
                return new List<BlogPost>();
            }

        }

        public async Task<List<BlogPost>> GetLatestPostsAsync(int limit = 6)
        {
            var response = await _client
                .From<BlogPost>()
                .Select("*")
                .Filter("status", Supabase.Postgrest.Constants.Operator.Equals, "published")
                .Order("published_on", Supabase.Postgrest.Constants.Ordering.Descending)
                .Limit(limit)
                .Get();

            return response.Models ?? new List<BlogPost>();
        }

        public async Task<int> CountPostsByStatusAsync(string status)
        {
            var response = await _client
                .From<BlogPost>()
                .Filter("Status", Supabase.Postgrest.Constants.Operator.Equals, status)
                .Get();
            return response.Models.Count;
        }

        public async Task<List<BlogPost>> GetPostsByCategoryAsync(Guid categoryId)
        {
            try
            {
                var response = await _client
                    .From<BlogPost>()
                    .Where(p => p.CategoryId == categoryId)
                    .Order(x => x.CreatedOn, Supabase.Postgrest.Constants.Ordering.Descending)
                    .Get();

                return response.Models ?? new List<BlogPost>();
            }
            catch
            {
                return new List<BlogPost>();
            }
        }


        // ✅ Get all scheduled (unpublished) posts
        public async Task<List<BlogPost>> GetScheduledPostsAsync()
        {
            var response = await _client
                .From<BlogPost>()
                .Filter("is_published", Operator.Equals, false)
                .Filter("scheduled_publish_date", Operator.Is, (string?)null)
                .Order("scheduled_publish_date", Ordering.Ascending)
                .Get();

            return response.Models ?? new List<BlogPost>();
        }

        // ✅ Force publish now (manual trigger)
        public async Task<bool> ForcePublishPostAsync(Guid postId)
        {
            var now = DateTime.UtcNow;
            var response = await _client
                .From<BlogPost>()
                .Where(x => x.Id == postId)
                .Set(x => x.IsPublished, true)
                .Set(x => x.Status, "Published")
                .Set(x => x.PublishedOn, now)
                .Update();

            return response?.Models?.Any() ?? false;
        }

        // ✅ Cancel scheduled post
        public async Task<bool> CancelScheduledPostAsync(Guid postId)
        {
            var response = await _client
                .From<BlogPost>()
                .Where(x => x.Id == postId)
                .Set(x => x.IsPublished, false)
                .Set(x => x.Status, "Draft")
                .Update();

            return response?.Models?.Any() ?? false;
        }

        public async Task IncrementViewCountAsync(Guid postId)
        {
            var response = await _client
                .From<PostStats>()
                .Filter("post_id", Supabase.Postgrest.Constants.Operator.Equals, postId)
                .Get();

            var stat = response.Models.FirstOrDefault();

            if (stat == null)
            {
                await _client.From<PostStats>().Insert(new PostStats
                {
                    PostId = postId,
                    Views = 1,
                    Likes = 0,
                    CommentsCount = 0,
                    LastViewedAt = DateTime.UtcNow
                });
            }
            else
            {
                stat.Views++;
                stat.LastViewedAt = DateTime.UtcNow;
                await _client.From<PostStats>().Update(stat);
            }
        }

        // 🔹 Increment post likes
        public async Task<bool> LikePostAsync(Guid postId)
        {
            var response = await _client
                .From<PostStats>()
                .Filter("post_id", Supabase.Postgrest.Constants.Operator.Equals, postId)
                .Get();

            var stat = response.Models.FirstOrDefault();

            if (stat == null)
            {
                await _client.From<PostStats>().Insert(new PostStats
                {
                    PostId = postId,
                    Views = 0,
                    Likes = 1
                });
            }
            else
            {
                stat.Likes++;
                await _client.From<PostStats>().Update(stat);
            }

            return true;
        }

        // 🔹 Update comment count after a new comment
        public async Task UpdateCommentCountAsync(Guid postId)
        {
            var comments = await _client
                .From<Comment>()
                .Filter("post_id", Supabase.Postgrest.Constants.Operator.Equals, postId)
                .Get();

            int count = comments.Models.Count;

            var response = await _client
                .From<PostStats>()
                .Filter("post_id", Supabase.Postgrest.Constants.Operator.Equals, postId)
                .Get();

            var stat = response.Models.FirstOrDefault();

            if (stat == null)
            {
                await _client.From<PostStats>().Insert(new PostStats
                {
                    PostId = postId,
                    CommentsCount = count
                });
            }
            else
            {
                stat.CommentsCount = count;
                await _client.From<PostStats>().Update(stat);
            }
        }

        // 🔹 Get stats for a post
        public async Task<PostStats?> GetPostStatsAsync(Guid postId)
        {
            var response = await _client
                .From<PostStats>()
                .Filter("post_id", Supabase.Postgrest.Constants.Operator.Equals, postId)
                .Get();

            return response.Models.FirstOrDefault();
        }


        public async Task<int> GetTotalViewsAsync()
        {
            var response = await _client.From<PostStats>().Select("views").Get();
            return response.Models?.Sum(x => x.Views) ?? 0;
        }

        public async Task<int> GetTotalLikesAsync()
        {
            var response = await _client.From<PostStats>().Select("likes").Get();
            return response.Models?.Sum(x => x.Likes) ?? 0;
        }

        // 📊 Weekly view analytics
        public async Task<List<AnalyticsPoint>> GetWeeklyViewDataAsync()
        {
            var response = await _client.Rpc("get_weekly_views", new { });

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
                    _logger.LogInformation($"Error parsing analytics data: {ex.Message}");
                }
            }

            return results;
        }

        // 📊 Weekly like analytics
        public async Task<List<AnalyticsPoint>> GetWeeklyLikeDataAsync()
        {
            var response = await _client.Rpc("get_weekly_likes", new { });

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
                    _logger.LogInformation($"Error parsing analytics data: {ex.Message}");
                }
            }

            return results;
        }
    }
}



