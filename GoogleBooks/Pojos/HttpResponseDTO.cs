namespace GoogleBooks.Pojos
{
    public class HttpResponseDTO
    {
        public bool IsSuccess { get; set; }
        public int StatusCode { get; set; }
        public object Body { get; set; }
        public Dictionary<string, IEnumerable<string>> Headers { get; set; } = new();
        public string ErrorMessage { get; set; }
    }
}