using System.Data.SqlTypes;
using ClassLibrary1;
class Library 
{
	public int BookLimit { get; set; }
	private static List<Book> books = new List<Book>();

	public void AddBook(Book book)
	{
		for (int i = 0; i < books.Count; i++)
		{
			if (books[i].IsDeleted == false)
			{
				if (books[i].Name == book.Name)
				{
					throw new AlreadyExistsException();
				}

			}
			books.Add(book);
		}
	}
	public Book GetBookById(int? id)
	{
		for (int i = 0; i < books.Count; i++)
		{
			if (id == null)

				throw new NullReferenceException();


			if (books[i].IsDeleted == false && books[i].Id == id)
			{
					return books[i];
			}

		}

		return null;
	}
	public List<Book> GetAllBooks()
	{
		List<Book> newBooks = new List<Book>();
		foreach (var item in books)
		{
			newBooks.Add(item);
		}

		return newBooks;
	}
	public void DeleteBookById(int? id)
	{
		for (int i = 0; i < books.Count; i++)
		{
			if (id == null)

				throw new NullReferenceException();


			if (books[i].IsDeleted == false && books[i].Id == id)
			{
				books[i].IsDeleted = true;

			}
			else
			{
				throw new NotFoundException();
			}

		}
	}
	public void EditBookName(int? id)
	{
		for (int i = 0; i < books.Count; i++)
		{
			if (id == null)

				throw new NullReferenceException();


			if (books[i].Id ==  id)
			{
				books[i].Name = Console.ReadLine();

			}
			else
			{
				throw new NotFoundException();
			}

		}
	}
	public List<Book> FilterByPageCount(int minpagecount, int maxpagecount)
	{
		List<Book> FiltredCountBooks = new List<Book>();

		for (int i = 0; i < books.Count; i++)
		{
			if (books[i].IsDeleted == false && books[i].PageCount >= minpagecount && books[i].PageCount <= maxpagecount)
			{
				FiltredCountBooks.Add(books[i]);

			}

		}

			return FiltredCountBooks;


	}




}


//????
		


