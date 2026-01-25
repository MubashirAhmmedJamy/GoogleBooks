using GoogleBooks.Pojos;

namespace GoogleBooks.Services.Http
{
    public interface IHttpClientService
    {
        Task<HttpResponseDTO> SendAsync(
        string url,
        HttpMethod method,
        object body = null,
        Dictionary<string, string> headers = null,
        TimeSpan? timeout = null
    );
    }
}
