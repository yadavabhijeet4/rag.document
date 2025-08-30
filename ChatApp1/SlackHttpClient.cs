using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace webexwebapp
{
    public class SlackHttpClient : ISlackHttpClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _accessToken;

        public SlackHttpClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _accessToken = configuration["Slack:AccessToken"] ?? string.Empty;
            _httpClient.BaseAddress = new System.Uri(configuration["Slack:BaseUrl"] ?? "https://slack.com/api/");
        }

        public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
            return await _httpClient.SendAsync(request);
        }
    }
}
