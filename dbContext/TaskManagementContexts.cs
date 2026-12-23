using Microsoft.EntityFrameworkCore;
using TASK_MANAGEMENT.models;
using TASK_MANAGEMENT.Models;

namespace TASK_MANAGEMENT.dbContext
{
    public class TaskManagementContexts : DbContext
    {
        public TaskManagementContexts(DbContextOptions<TaskManagementContexts> options)
           : base(options)
        {
            // options 
            // sql provider : sql server , oracle , mysql 
            // connection string 
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // seeding the lookups into the database
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Lookup>().HasData(
                new Lookup { Id= 1 ,MajorCode=1 , MinorCode=0 , Name="Task Status"},
                new Lookup { Id= 2 ,MajorCode=1 , MinorCode=1 , Name="Initiated"},
                new Lookup { Id= 3 ,MajorCode=1 , MinorCode=2 , Name="In Progress"},
                new Lookup { Id= 4 ,MajorCode=1 , MinorCode=3 , Name="Completed"},
                new Lookup { Id= 5 ,MajorCode=1 , MinorCode=4 , Name="Cancelled"}
                );

            modelBuilder.Entity<User>().HasIndex(x => x.UserName)
                .IsUnique();

            modelBuilder.Entity<User>().HasIndex(x => x.Email)
                .IsUnique();


        }

        public DbSet<User> user { set; get; }
        public DbSet<Tasks> tasks { set; get; }
       public DbSet<Lookup> Lookup { set; get; }

    }
}
