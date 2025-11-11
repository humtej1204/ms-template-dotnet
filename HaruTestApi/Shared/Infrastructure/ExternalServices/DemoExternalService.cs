using HaruTestApi.Core.Exceptions.CommonExceptions;
using HaruTestApi.Shared.Domain.Interfaces.ExternalServices;
using System.Text.Json;

namespace HaruTestApi.Shared.Infrastructure.ExternalServices
{
    public class DemoExternalService : IDemoExternalService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<DemoExternalService> _logger;

        public DemoExternalService(HttpClient httpClient, ILogger<DemoExternalService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }


        public async Task<IEnumerable<object>> GetAllPosts()
        {
            try
            {
                var response = await _httpClient.GetAsync("/posts");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("⚠️ Error al obtener posts: {StatusCode}", response.StatusCode);
                    throw new NotFound($"Error: {response.StatusCode}");
                }

                var content = await response.Content.ReadAsStringAsync();
                var posts = JsonSerializer.Deserialize<IEnumerable<object>>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return posts;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting posts");
                throw;
            }
        }

        public async Task<object> GetPostById(int postId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/posts/{postId}");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("⚠️ Error al obtener post con {postId}: {StatusCode}", postId, response.StatusCode);
                    throw new NotFound($"Error: {response.StatusCode}");
                }

                var content = await response.Content.ReadAsStringAsync();
                var post = JsonSerializer.Deserialize<object>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return post;
            } catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting post with ID {postId}");
                throw;
            }
        }
    }
}
