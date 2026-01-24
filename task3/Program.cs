namespace task3
{
    class Book
    {
        public string Title;
        public string Author;
        public int ISBN;
        public bool Available;

        public Book(string title, string author, int iSBN)
        {
            this.Title = title;
            this.Author = author;
            this.ISBN = iSBN;
            this.Available = true;
        }

    }
    class Library
    {
        public List<Book> Books = new List<Book>();

        public void AddBook(Book book)
        {
            Books.Add(book);
            Console.WriteLine(" Book added successfully ^_^ ");
        }

        public void Search(string title)
        {
            bool found = false;

            foreach (Book book in Books)
            {
                if (book.Title.ToLower().Contains(title.ToLower()))
                {
                    Console.WriteLine(
                        $"Title: {book.Title}, Author: {book.Author}, ISBN: {book.ISBN}, Available: {book.Available}"
                    );
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine($"This book with the title {title} is not found -_- .");
            }
        }

        public void BorrowBook(int isbn)
        {
            foreach (Book book in Books)
            {
                if (book.ISBN == isbn)
                {
                    if (book.Available)
                    {
                        book.Available = false;
                        Console.WriteLine("You have borrowed the book ^_^ ...");
                    }
                    else
                    {
                        Console.WriteLine("The book is unavailable -_- ...");
                    }
                    return;
                }
            }
            Console.WriteLine("Book not found -_- ...");
        }

        public void ReturnBook(int isbn)
        {
            foreach (Book book in Books)
            {
                if (book.ISBN == isbn)
                {
                    book.Available = true;
                    Console.WriteLine("You have returned the book ^_^ ...");
                    return;
                }
            }
            Console.WriteLine("Book not found -_- ...");
        }
    }


    internal class Program
    {
             static void Main()
            {
                Library library = new Library();

                library.AddBook(new Book("The Great Gatsby", "F. Scott Fitzgerald", 123));
                library.AddBook(new Book("1984", "George Orwell", 456));
                library.AddBook(new Book("Clean Code", "Robert Martin", 789));
                library.AddBook(new Book("The Pragmatic Programmer", "Andrew Hunt", 101112));
                library.AddBook(new Book("Design Patterns", "Erich Gamma", 131415));
                bool running = true;
                 Console.WriteLine("1- Add Book");
                 Console.WriteLine("2- Search Book");
                 Console.WriteLine("3- Borrow Book");
                 Console.WriteLine("4- Return Book");
                 Console.WriteLine("5- Exit");
            while (running)
                {
                    Console.Write("Choose: ");
                    int choice = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            Console.Write("Enter title: ");
                            string title = Console.ReadLine();
                            Console.Write("Enter author: ");
                            string author = Console.ReadLine();
                            Console.Write("Enter ISBN: ");
                            int isbn = Convert.ToInt32(Console.ReadLine());
                            library.AddBook(new Book(title, author, isbn));
                            break;
                        case 2:
                            Console.Write("Enter title: ");
                             title = Console.ReadLine();
                             library.Search(title);
                            break;

                        case 3:
                            Console.Write("Enter ISBN: ");
                            int borrowIsbn = Convert.ToInt32(Console.ReadLine());
                            library.BorrowBook(borrowIsbn);
                            break;

                        case 4:
                            Console.Write("Enter ISBN: ");
                            int returnIsbn = Convert.ToInt32(Console.ReadLine());
                            library.ReturnBook(returnIsbn);
                            break;

                        case 5:
                            Console.WriteLine("Goodbye ^_^ ");
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Invalid choice -_- ...");
                            break;
                    }
                }
            }
        }
    }

