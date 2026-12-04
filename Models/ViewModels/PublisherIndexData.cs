namespace Bota_Daniel_Lab2.Models.ViewModels
{
    public class PublisherIndexData
    {
        public IEnumerable<Publisher> Publishers { get; set; } = Enumerable.Empty<Publisher>();
        public IEnumerable<Book>? Books { get; set; }
    }
}
