namespace BackEnd.Models
{
	public class BodyInfo
	{
		public int Id { get; set; }
		public float Height { get; set; }
		public float Weight { get; set; }
		public int Age { get; set; }

		public int UserId { get; set; }
		public User User { get; set; }
	}

}
