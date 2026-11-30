namespace fortumakov.book
{
    public class BookCollection
    {
        private Book[] Books;

        public BookCollection(Book[] books)
        {
            Books = books;
        }

        public void Sort(BookComparer sort)
        {
            if (Books == null && sort == null) return;

            for (int i = 0; i < Books.Length - 1; i++)
            {
                bool isOff = false;
                for (int j = 0; j < Books.Length - i - 1; j++)
                {
                    if (sort(Books[j], Books[j + 1]) > 0)
                    {
                        Book temp = Books[j];
                        Books[j] = Books[j + 1];
                        Books[j + 1] = temp;
                    }
                    else
                    {
                        isOff = true;
                    }
                }
                 if (isOff)
                {
                    break;
                }
            }
        }

        public void PrintAll()
        {
            foreach (Book book in Books)
            {
                Console.WriteLine(book);
            }
        }

        public static int CompareByTitle(Book book1,  Book book2)
        {
            string title1 = book1.Title.ToLower();
            string title2 = book2.Title.ToLower();

            return string.Compare(title1, title2);
        }

        public static int CompareByAuthor(Book book1, Book book2)
        {
            string author1 = book1.Author.ToLower();
            string author2 = book2.Author.ToLower();

            return string.Compare(author1, author2);
        }

        public static int CompareByPublisherHouse(Book book1, Book book2)
        {
            string publisher1 = book1.PublishingHouse.ToLower();
            string publisher2 = book2.PublishingHouse.ToLower();

            return string.Compare(publisher1, publisher2);
        }
    }
}
