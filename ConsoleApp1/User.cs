using System.Data;
using System.Security.Cryptography.X509Certificates;
using ClassLibrary1;
class User : IEntity
{
	private static int _id;
	public int Id { get; }
	public string UserName { get; set; }
	public string Email { get; set; }
	public UserRole Role { get; set; }

	public User(string username, string email, UserRole role)
	{
		UserName = username;
		Email = email;
		Role = role;
		_id++;
		Id = _id++;
		
	}

	public string ShowInfo()
	{
		return $"Id: {Id} UserName: {UserName} Email: {Email} Role: {Role}";
	}

}
