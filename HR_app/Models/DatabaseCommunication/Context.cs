using Microsoft.EntityFrameworkCore;

namespace HR_app.Models.DatabaseCommunication
{
    public class Context : DbContext
    {
        public Context(DbContextOptions options) : base(options) { }

        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Skill> Skills { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Candidate>()
                .HasIndex(k => k.Email)
                .IsUnique();

            modelBuilder.Entity<Candidate>()
                .HasIndex(k => k.ContactNumber)
                .IsUnique();

            modelBuilder.Entity<Skill>()
                .HasIndex(k => k.Name)
                .IsUnique();


            modelBuilder.Entity<Candidate>()
                .HasMany(c => c.Skills)
                .WithMany(s => s.Candidates)
                .UsingEntity(j =>
                {
                    j.ToTable("CandidateSkill");

                    j.HasData(
                        new { CandidatesId = 1, SkillsId = 1 },
                        new { CandidatesId = 1, SkillsId = 2 },
                        new { CandidatesId = 1, SkillsId = 5 },
                        new { CandidatesId = 1, SkillsId = 6 },

                        new { CandidatesId = 2, SkillsId = 4 },
                        new { CandidatesId = 2, SkillsId = 5 },

                        new { CandidatesId = 3, SkillsId = 3 },
                        new { CandidatesId = 3, SkillsId = 4 },
                        new { CandidatesId = 3, SkillsId = 6 },
                        new { CandidatesId = 3, SkillsId = 8 },

                        new { CandidatesId = 4, SkillsId = 5 },
                        new { CandidatesId = 4, SkillsId = 6 },
                        new { CandidatesId = 4, SkillsId = 7 },

                        new { CandidatesId = 5, SkillsId = 1 },
                        new { CandidatesId = 5, SkillsId = 5 },
                        new { CandidatesId = 5, SkillsId = 7 },
                        new { CandidatesId = 5, SkillsId = 8 },

                        new { CandidatesId = 6, SkillsId = 2 },
                        new { CandidatesId = 6, SkillsId = 5 },
                        new { CandidatesId = 6, SkillsId = 6 }


                    );
                });
            modelBuilder.Entity<Candidate>().HasData(
                new Candidate
                {
                    Id = 1,
                    Name = "Marko Markovic",
                    Email = "marko@gmail.com",
                    ContactNumber = "0601234567",
                    DateOfBirth = new DateTime(1996, 05, 12)
                },
                new Candidate
                {
                    Id = 2,
                    Name = "Katarina Petrovic",
                    Email = "katarina@gmail.com",
                    ContactNumber = "0612345678",
                    DateOfBirth = new DateTime(1997, 07, 20)
                },
                new Candidate
                {
                    Id = 3,
                    Name = "Jovan Jovanovic",
                    Email = "jovan@gmail.com",
                    ContactNumber = "0623456789",
                    DateOfBirth = new DateTime(1999, 01, 08)
                },
                new Candidate
                {
                    Id = 4,
                    Name = "Nikola Nikolic",
                    Email = "nikola@gmail.com",
                    ContactNumber = "0635559879",
                    DateOfBirth = new DateTime(1998, 06, 18)
                },
                new Candidate
                {
                    Id = 5,
                    Name = "Djordje Krstic",
                    Email = "djordje@gmail.com",
                    ContactNumber = "0641213333",
                    DateOfBirth = new DateTime(1994, 08, 21)
                },
                new Candidate
                {
                    Id = 6,
                    Name = "Stefan Milosevic",
                    Email = "stefan@gmail.com",
                    ContactNumber = "0627771213",
                    DateOfBirth = new DateTime(2000, 04, 04)
                }

            );
            modelBuilder.Entity<Skill>().HasData(
                new Skill { Id = 1, Name = "C#" },
                new Skill { Id = 2, Name = "SQL" },
                new Skill { Id = 3, Name = "Python" },
                new Skill { Id = 4, Name = "JavaScript" },
                new Skill { Id = 5, Name = "Java" },
                new Skill { Id = 6, Name = "English" },
                new Skill { Id = 7, Name = "German" },
                new Skill { Id = 8, Name = "Russian" }
            );
        }

     }
}
