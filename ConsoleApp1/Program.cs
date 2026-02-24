using System.Security.Principal;
using ClassLibrary1;

class Program
{
	public static void Main(string[] args)
	{
		Console.WriteLine("UserName: ");
		Console.WriteLine("Email: ");


		User user = new User(Console.ReadLine(), Console.ReadLine(), UserRole.Admin);
		Book book = new Book("Programming C#", "xx", 800);

		Library library = new Library();

		Console.WriteLine("MENU");
		Console.WriteLine("1 - Add book");
		Console.WriteLine("2 - Get book by id");
		Console.WriteLine("3 - Get all books");
		Console.WriteLine("4 - Delete book by id");
		Console.WriteLine("5 - Edit book name");
		Console.WriteLine("6 - Filter by page count");
		Console.WriteLine("7 - Quit");

		

		while (true)
		{
			int number = int.Parse(Console.ReadLine());

			if (number == 1)
			{
				Console.Write("Name: ");
				string name = Console.ReadLine();

				Console.Write("Author: ");
				string author = Console.ReadLine();

				Console.Write("Page count: ");
				int page = int.Parse(Console.ReadLine());

				Book book1 = new Book(name, author, page);

				library.AddBook(book1);
			}
			else if (number == 2)
			{
				Console.WriteLine("Enter Id: ");
				int? id = int.Parse(Console.ReadLine());

				Book book1 = library.GetBookById(id);

				if (book1 != null)
					book1.ShowInfo();
			}
			else if (number == 3)
			{
				List<Book> books = library.GetAllBooks();

				foreach (var item in books)
					item.ShowInfo();
			}
			else if (number == 4)
			{
				Console.WriteLine("Enter Id: ");
				int? id = int.Parse(Console.ReadLine());
				library.DeleteBookById(id);
			}
			else if (number == 5)
			{
				Console.WriteLine("Enter Id: ");
				int? id = int.Parse(Console.ReadLine());
				library.EditBookName(id);
			}

			else if (number == 6)
			{
				Console.WriteLine("Enter Min page count: ");
				int minpagecount = int.Parse(Console.ReadLine());

				Console.WriteLine("Enter Max page count: ");
				int maxpagecount = int.Parse(Console.ReadLine());
				List<Book> books = library.FilterByPageCount(minpagecount, maxpagecount);

				foreach (var item in books)
					item.ShowInfo();

			}
			else if (number == 7)
			{
				break;
			}

		}
	}
}
