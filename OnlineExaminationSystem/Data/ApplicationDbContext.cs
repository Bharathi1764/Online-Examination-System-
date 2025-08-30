using Microsoft.EntityFrameworkCore;
using OnlineExaminationSystem.Models;

namespace OnlineExaminationSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Result> Results { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Data
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin", PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin"), Role = "Admin" },
                new User { Id = 2, Username = "teacher", PasswordHash = BCrypt.Net.BCrypt.HashPassword("teacher"), Role = "Teacher" },
                new User { Id = 3, Username = "student", PasswordHash = BCrypt.Net.BCrypt.HashPassword("student"), Role = "Student" }
            );

            modelBuilder.Entity<Exam>().HasData(
                new Exam { Id = 1, Name = "C# Basics", Duration = 30 },
                new Exam { Id = 2, Name = "ASP.NET Core", Duration = 60 }
            );

            modelBuilder.Entity<Question>().HasData(
                new Question { Id = 1, ExamId = 1, Text = "What is C#?", OptionA = "A programming language", OptionB = "A database", OptionC = "An operating system", OptionD = "A browser", CorrectAnswer = "A" },
                new Question { Id = 2, ExamId = 1, Text = "What is the latest version of C#?", OptionA = "10", OptionB = "11", OptionC = "12", OptionD = "13", CorrectAnswer = "C" },
                new Question { Id = 3, ExamId = 2, Text = "What is ASP.NET Core?", OptionA = "A framework for building web apps", OptionB = "A database", OptionC = "An operating system", OptionD = "A browser", CorrectAnswer = "A" },
                new Question { Id = 4, ExamId = 2, Text = "What is the latest version of ASP.NET Core?", OptionA = "6", OptionB = "7", OptionC = "8", OptionD = "9", CorrectAnswer = "C" }
            );
        }
    }
}
