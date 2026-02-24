class Book : IEntity
{
	private static int _id;
	public int Id { get; }
	public string Name { get; set; }
	public string AuthorName { get; set; }
	public int PageCount { get; set; }
	public bool IsDeleted { get; set; }

	public Book(string name, string authorname, int pagecount)
	{
		Name = name;
		AuthorName = authorname;
		PageCount = pagecount;
		IsDeleted = false;
		_id++;
		Id = _id++;
	}
	public string ShowInfo()
	{
		return $"Id: {Id} Name: {Name} AuthorName: {AuthorName} PageCount: {PageCount} IsDeleted: {IsDeleted}";
	}
}