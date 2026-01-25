namespace GoogleBooks.Models
{
    public class Book
    {
        public string Title { get; set; }
        public List<string> Authors { get; set; }
        public string PublishedDate { get; set; }
        public int PageCount { get; set; }
        public string PreviewLink { get; set; }
    }
}
