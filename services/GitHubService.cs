using models.Dtos;
using System.Net.Http.Headers;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace WebApplication1.services
{
    public class GitHubService
    {
        public readonly IConfiguration _config;
        public GitHubService(IConfiguration config)
        {
            _config = config;
        }
        public async Task<GitHubTokenDto> ExchangeCodeForTokenAsync(GitHubCodeDto dto)
        {
            using var client = new HttpClient();

            var parameters = new Dictionary<string, string>
            {
                { "client_id", "Ov23liCktt04rNqSpZg7" },
                { "client_secret", "3873f3b84a0ab26b5906965278def5ae08a83fe6" },
                { "code", dto.code  },
                { "redirect_uri", "com.virtualpet://oauth2redirect" }
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "https://github.com/login/oauth/access_token")
            {
                Content = new FormUrlEncodedContent(parameters)
            };

            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var tokens = JsonSerializer.Deserialize<GitHubTokenDto>(json);

            return tokens;
        }
        public async Task<UserInfoDto> ExchangeTokenForInfo(GitHubTokenDto dto)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", dto.access_token);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("MauiApp1");

            var userJson = await client.GetStringAsync("https://api.github.com/user");
            var user = JsonSerializer.Deserialize<UserInfoDto>(userJson);
            return user;
        }
    }
}
