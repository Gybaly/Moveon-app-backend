namespace BackEnd.Data;
	using BackEnd.Models;
    using global::BackEnd.Models;
	using Microsoft.EntityFrameworkCore;



	public class AppDbContext : DbContext
	{
		public DbSet<User> Users { get; set; }
		public DbSet<BodyInfo> BodyInfos { get; set; }
		public DbSet<Progress> Progresses { get; set; }

		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{
		}
	}



