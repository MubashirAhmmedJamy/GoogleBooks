using GoogleBooks.Services.Http;
using Microsoft.AspNetCore.Mvc;

namespace GoogleBooks.Controllers
{
    [ApiController]
    [Route("/api/v1")]
    public class GetBooks: ControllerBase
    {

        private readonly IHttpClientService httpClientService;


        public GetBooks(IHttpClientService httpClientService)
        {
            this.httpClientService = httpClientService;
        }


        [HttpGet("call-google-books")]
        public async Task<IActionResult> CallGoogleBooks()
        {
            var response = await httpClientService.SendAsync("https://www.googleapis.com/books/v1/volumes?q=java",HttpMethod.Get);
            return Ok(response);
        }


        [HttpPost("add-book-to-shelf")]
        public async Task<IActionResult> AddBookToShelf()
        {
            // URL for adding a book to a specific shelf (requires authenticated user)
            string url = "https://www.googleapis.com/books/v1/mylibrary/bookshelves/0/addVolume";

            // Example body: the volumeId of the book you want to add
            var body = new
            {
                volumeId = "zyTCAlFPjgYC" // replace with actual volume ID
            };

            // Authorization header (Bearer token from OAuth 2.0)
            var headers = new Dictionary<string, string>
    {
        { "Authorization", "Bearer YOUR_ACCESS_TOKEN" }
    };

            // Call POST API
            var response = await httpClientService.SendAsync(
                url,
                HttpMethod.Post,
                body,
                headers
            );

            return Ok(response);
        }
    }
}