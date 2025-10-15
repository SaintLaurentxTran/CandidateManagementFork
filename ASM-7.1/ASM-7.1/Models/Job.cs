using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASM_7._1.Models
{
    [Table("Job")]
    public class Job
    {
        [Key]
        public int JobId { get; set; }

        [StringLength(100)]
        public string JobTitle { get; set; }

        [StringLength(200)]
        public string JobDescription { get; set; }

        public int RequiredSkillId { get; set; }

        public int RequiredExperience { get; set; }

        public decimal RequiredMaxSalary { get; set; }

        [ForeignKey("RequiredSkillId")]
        public virtual Skill Skill { get; set; }
    }
}
