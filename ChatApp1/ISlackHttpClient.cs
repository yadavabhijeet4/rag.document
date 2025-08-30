using System.Net.Http;
using System.Threading.Tasks;

namespace webexwebapp
{
    public interface ISlackHttpClient
    {
        Task<HttpResponseMessage> SendAsync(HttpRequestMessage request);
    }
}
