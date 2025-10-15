using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace ASM_7._1.Models
{
    public partial class Model1 : DbContext
    {
        public Model1() : base("name=Model1")
        {
        }

        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<Job> Jobs { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Bảng trung gian CandidateSkill
            modelBuilder.Entity<Candidate>()
                .HasMany(c => c.Skills)
                .WithMany(s => s.Candidates)
                .Map(cs =>
                {
                    cs.ToTable("CandidateSkill");
                    cs.MapLeftKey("CVNo");
                    cs.MapRightKey("SkillNo");
                });
        }

    }
}
