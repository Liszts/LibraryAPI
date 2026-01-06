namespace LibraryApi.Models
{
    public class Copy
    {
        public int Id { get; init; }
        public int BookId { get; init; }
        public Book? Book { get; init; }
        public bool IsAvailable { get; init; } = true;
    }
}