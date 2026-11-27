using Properties_Namespaces;
using System.Xml.Linq;

internal class Program
{
    static List<Book> books = new List<Book>();
    public static Book search_the_book()
    {
        int choice = -1;
        Console.WriteLine("1 - Name");
        Console.WriteLine("2 - Author");
        Console.WriteLine("3 - Genre");
        Console.WriteLine("4 - Publication year");
        Console.Write("Select by which indication you want to search book: ");
        choice = Convert.ToInt32(Console.ReadLine());


        if (choice < 1 || choice > 4)
        {
            Console.WriteLine("Error 404\n Choice must to be from 1 - 4");
        }

        string book_name = "";
        string book_author = "";
        string book_genre = "";
        int book_year = 0;
        switch (choice)
        {
            case 1:
                Console.Write("Enter name of the book: ");
                book_name = Console.ReadLine();

                for (int i = 0; i < books.Count(); i++)
                {
                    if (book_name == books[i].Name)
                    {
                        return books[i];
                    }
                }
                break;
            case 2:
                Console.Write("Enter author of the book: ");
                book_author = Console.ReadLine();

                for (int i = 0; i < books.Count(); i++)
                {
                    if (book_author == books[i].Author)
                    {
                        return books[i];
                    }
                }
                break;
            case 3:
                Console.Write("Enter genre of the book: ");
                book_genre = Console.ReadLine();

                for (int i = 0; i < books.Count(); i++)
                {
                    if (book_genre == books[i].Genre)
                    {
                        return books[i];
                    }
                }
                break;
            case 4:
                Console.Write("Enter publication year of this book: ");
                book_year = Convert.ToInt32(Console.ReadLine());

                for (int i = 0; i < books.Count(); i++)
                {
                    if (book_year == books[i].Publication_year)
                    {
                        return books[i];
                    }
                }
                break;
        }
        return null;
    }

    public static void Add_book()
    {
        string book_name = "";
        Console.Write("Enter name of the book: ");
        book_name = Console.ReadLine();
        string book_author = "";
        Console.Write("Enter author of the book: ");
        book_author = Console.ReadLine();
        string book_genre = "";
        Console.Write("Enter genre of the book: ");
        book_genre = Console.ReadLine();
        int book_year = 0;
        Console.Write("Enter publication year of this book: ");
        book_year = Convert.ToInt32(Console.ReadLine());

        Book book = new Book(book_name, book_author, book_genre, book_year);
        books.Add(book);
    }

    public static void Del_book()
    {
        Book book = search_the_book();
        books.Remove(book);
    }

    public static void Print()
    {
        for (int i = 0; i < books.Count; i++)
        {
            Console.WriteLine(books[i]);
        }
    }
    private static void Main(string[] args)
    {
        bool isRunning = true;

        do
        {
            int choice = -1;
            Console.WriteLine("1 - Search the book");
            Console.WriteLine("2 - Add the book");
            Console.WriteLine("3 - Remove the book");
            Console.WriteLine("4 - Print");
            Console.Write("Enter choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            if (choice < 1 || choice > 4)
            {
                Console.WriteLine("Error 404\nChoice must to be from 1 - 4");
            }

            switch (choice)
            {
                case 1:
                    Book book = search_the_book();
                    Console.WriteLine(book);
                    break;
                case 2:
                    Add_book();
                    break;
                case 3:
                    Del_book();
                    break;
                case 4:
                    Print();
                    break;
            }

        } while (isRunning);

    }
}