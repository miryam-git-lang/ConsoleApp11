namespace ClassLibrary1
{
	public class CapacityLimitException : Exception
	{
		public CapacityLimitException() : base("Limit")
		{
		}
		public CapacityLimitException(string message):base(message)
		{
		}
	}
	public class AlreadyExistsException : Exception
	{
		public AlreadyExistsException() : base("This book is already exists")
		{
		}
		public AlreadyExistsException(string message) : base(message)
		{
		}
	}
	public class NotFoundException : Exception
	{
		public NotFoundException() : base("Book is not found")
		{
		}
		public NotFoundException(string message) : base(message)
		{
		}
	}

}
