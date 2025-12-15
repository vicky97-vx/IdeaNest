using IdeaNest.Components.Models;
using Supabase;
using Supabase.Postgrest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IdeaNest.Components.Services
{
    public class LikeService
    {
        private readonly Supabase.Client _client;

        public LikeService(Supabase.Client client)
        {
            _client = client;
        }

        public async Task<bool> LikePostAsync(Guid postId, Guid userId)
        {
            try
            {
                var existing = await _client
                    .From<Like>()
                    .Where(l => l.PostId == postId && l.UserId == userId)
                    .Single();

                if (existing != null) return false;

                var like = new Like
                {
                    Id = Guid.NewGuid(),
                    PostId = postId,
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow
                };

                await _client.From<Like>().Insert(like);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UnlikePostAsync(Guid postId, Guid userId)
        {
             await _client
                .From<Like>()
                .Where(l => l.PostId == postId && l.UserId == userId)
                .Delete();

            return true;
        }

        public async Task<int> GetLikeCountAsync(Guid postId)
        {
            var result = await _client
                .From<Like>()
                .Where(l => l.PostId == postId)
                .Get();

            return result.Models.Count;
        }

        public async Task<bool> HasUserLikedAsync(Guid postId, Guid userId)
        {
            var result = await _client
                .From<Like>()
                .Where(l => l.PostId == postId && l.UserId == userId)
                .Get();

            return result.Models.Any();
        }
    }
}