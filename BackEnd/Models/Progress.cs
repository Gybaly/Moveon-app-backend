namespace BackEnd.Models
{
	public class Progress
	{
		public int Id { get; set; }
		public DateTime Date { get; set; }
		public float Weight { get; set; }

		public int UserId { get; set; }
		public User User { get; set; }
	}

}
