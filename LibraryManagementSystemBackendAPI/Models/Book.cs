namespace LibraryManagementSystemBackendAPI.Models
{
    public class Book
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Author { get; set; }

        public string Category { get; set; }

        public int Quantity { get; set; }
        public int PublishedYear { get; set; }
        public int ShelfLocation { get; set; }
        public string CoverImageURL { get; set; }
    }
}
