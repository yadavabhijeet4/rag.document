using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text;
using System.Collections.Generic;

namespace webexwebapp
{
    public class SlackApi
    {
        private readonly ISlackHttpClient _slackHttpClient;

        public SlackApi(ISlackHttpClient slackHttpClient)
        {
            _slackHttpClient = slackHttpClient;
        }

        public async Task<HttpResponseMessage> GetAllChannelsAsync()
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "conversations.list");
            var list = await _slackHttpClient.SendAsync(request);
            return list;
        }

        public async Task<HttpResponseMessage> PostMessageAsync(string channelId, string text)
        {
            var payload = new
            {
                channel = channelId,
                text = text
            };
            var json = JsonSerializer.Serialize(payload);
            var request = new HttpRequestMessage(HttpMethod.Post, "chat.postMessage")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            return await _slackHttpClient.SendAsync(request);
        }

        public async Task<HttpResponseMessage> GetChannelMessagesAsync(string channelId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"conversations.history?channel={channelId}");
            return await _slackHttpClient.SendAsync(request);
        }

        public async Task<List<string>> GetAllUsersInChannelAsync(string channelId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"conversations.members?channel={channelId}");
            var response = await _slackHttpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
                return new List<string>();

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<MembersResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return result?.Members ?? new List<string>();
        }

        public async Task<UserDetail> GetUserDetailsByIdAsync(string userId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"users.info?user={userId}");
            var response = await _slackHttpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
                return null;
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<UserInfoResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return result?.User;
        }

        public class MembersResponse
        {
            public List<string> Members { get; set; }
        }

        public class UserInfoResponse
        {
            public UserDetail User { get; set; }
        }

        public class UserDetail
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public string RealName { get; set; }
            public string Email { get; set; }
            public bool IsBot { get; set; }
        }
    }
}
