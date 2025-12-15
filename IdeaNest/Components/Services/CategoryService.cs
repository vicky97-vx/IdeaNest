using Supabase;
using Supabase.Postgrest;
using Microsoft.Extensions.Hosting;
using IdeaNest.Components.Models;

namespace IdeaNest.Components.Services
{
    public class CategoryService
    {
        private readonly Supabase.Client _client;

    

        public CategoryService(Supabase.Client client)
        {
            _client = client;
        }


        public async Task<List<Category>> GetAllAsync()
        {
            var response = await _client.From<Category>().Get();
            return response.Models;
        }


        public async Task<List<Category>> GetCategoriesAsync()
        {
            var response = await _client
                .From<Category>()
                .Select("id, name")
                .Order("id", Supabase.Postgrest.Constants.Ordering.Ascending)
                .Get();

            return response.Models ?? new List<Category>(); 
        }

        public async Task<List<BlogPost>> GetPostsByCategoryAsync(int categoryId)
        {
            var response = await _client
                .From<BlogPost>()
                .Select("*")
                .Filter("CategoryId", Supabase.Postgrest.Constants.Operator.Equals, categoryId)
                .Filter("status", Supabase.Postgrest.Constants.Operator.Equals, "published")
                .Order("published_on", Supabase.Postgrest.Constants.Ordering.Descending)
                .Limit(20)
                .Get();

            return response.Models ?? new List<BlogPost>();
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            var response = await _client
                .From<Category>()
                .Select("*")
                .Get();

            return response.Models ?? new List<Category>();
        }

        public async Task<bool> AddCategoryAsync(Category category)
        {
            category.Id = Guid.NewGuid();
            category.Slug = category.Name.ToLower().Replace(" ", "-");
            var result = await _client.From<Category>().Insert(category);
            return result.Models.Count > 0;
        }

        public async Task<bool> UpdateCategoryAsync(Category category)
        {
            var result = await _client.From<Category>().Update(category);
            return result.Models.Count > 0;
        }

        public async Task<bool> DeleteCategoryAsync(Guid id)
        {
            await _client.From<Category>().Where(c => c.Id == id).Delete(); 
            return true;
        }

        public async Task<bool> DeleteTagAsync(Guid id)
        {
            await _client
                .From<Tag>()
                .Where(t => t.Id == id)
                .Delete();

            return true;
        }


        public async Task<Category?> GetCategoryByIdAsync(Guid categoryId)
        {
            try
            {
                var response = await _client
                    .From<Category>()
                    .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, categoryId)
                    .Get();

                return response.Model;
            }
            catch
            {
                return null;
            }
        }


    }
}