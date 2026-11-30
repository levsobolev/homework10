namespace fortumakov.book
{
    public delegate int BookComparer(Book book1, Book book2);

    public class Book
    {
        public string Title { get; }
        public string Author {  get; }
        public string PublishingHouse {  get; }

        public Book(string title, string author, string publishingHouse)
        {
            Title = title;
            Author = author;
            PublishingHouse = publishingHouse;
        }

        public override string ToString()
        {
            return $"\"{Title}\" - {Author}, Издательство - {PublishingHouse}";
        }
    }
}
