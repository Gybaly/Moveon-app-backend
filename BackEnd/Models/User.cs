namespace BackEnd.Models
{
	public class User
	{
		public int Id { get; set; }
		public string FullName { get; set; }
		public string Email { get; set; }
		public string PasswordHash { get; set; }

		public BodyInfo BodyInfo { get; set; }
	}

}
