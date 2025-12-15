using IdeaNest.Components.Models;
using Supabase.Postgrest;

namespace IdeaNest.Components.Services
{
    public class TagService
    {
        private readonly Supabase.Client _client;

        public TagService(Supabase.Client client)
        {
            _client = client;
        }

        // 🟢 Get all tags
        public async Task<List<Tag>> GetAllTagsAsync()
        {
            var response = await _client.From<Tag>().Get();
            return response.Models;
        }

        // 🔵 Get tag by Id
        public async Task<Tag?> GetTagByIdAsync(Guid id)
        {
            var response = await _client
                .From<Tag>()
                .Filter("id", Constants.Operator.Equals, id)
                .Get();

            return response.Models.FirstOrDefault();
        }

        // 🟠 Add new tag
        public async Task<Tag?> AddTagAsync(Tag tag)
        {
            var response = await _client.From<Tag>().Insert(tag);
            return response.Models.FirstOrDefault();
        }

        // 🟣 Update existing tag
        public async Task<bool> UpdateTagAsync(Tag tag)
        {
            try
            {
                var response = await _client.From<Tag>().Update(tag);
                return response.Models.Any();
            }
            catch (Exception ex)
            {
                return false;

            }
        }

        // 🔴 Delete tag
        public async Task<bool> DeleteTagAsync(Guid id)
        {
            try
            {
                await _client
                    .From<Tag>()
                    .Where(x => x.Id == id)
                    .Delete();

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}