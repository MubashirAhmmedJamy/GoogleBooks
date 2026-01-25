using GoogleBooks.Pojos;
using System.Text;
using System.Text.Json;

namespace GoogleBooks.Services.Http
{
    public class HttpClientServiceImpl : IHttpClientService
    {
        private readonly HttpClient _httpClient;

        public HttpClientServiceImpl(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<HttpResponseDTO> SendAsync(string url, HttpMethod method, object body = null, Dictionary<string, string> headers = null, TimeSpan? timeout = null)
        {
            using var request = new HttpRequestMessage(method, url);

            // Add headers
            if (headers != null)
            {
                foreach (var header in headers)
                {
                    request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            // Add body
            if (body != null)
            {
                string jsonBody = body is string str ? str : JsonSerializer.Serialize(body);
                request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            }

            // Set timeout if provided
            if (timeout.HasValue)
                _httpClient.Timeout = timeout.Value;

            try
            {
                var response = await _httpClient.SendAsync(request);
                var responseBody = await response.Content.ReadAsStringAsync();


                object parsedBody = responseBody;

                // Try to parse JSON if possible
                try
                {
                    parsedBody = JsonSerializer.Deserialize<object>(responseBody);
                }
                catch
                {
                    parsedBody = responseBody;
                }

                return new HttpResponseDTO
                {
                    IsSuccess = response.IsSuccessStatusCode,
                    StatusCode = (int)response.StatusCode,
                    Body = parsedBody,
                    Headers = response.Headers.ToDictionary(h => h.Key, h => h.Value)
                };
            }
            catch (Exception ex)
            {
                return new HttpResponseDTO
                {
                    IsSuccess = false,
                    StatusCode = 0,
                    Body = null,
                    ErrorMessage = ex.Message
                };
            }
        }
    }
}
