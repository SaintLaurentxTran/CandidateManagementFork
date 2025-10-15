using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASM_7._1.Models
{
    [Table("Candidate")]
    public class Candidate
    {
        [Key]
        public int CVNo { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; }

        [StringLength(100)]
        public string EmailAddress { get; set; }

        public int WorkExperienceYear { get; set; }

        public decimal ExpectedSalary { get; set; }

        public virtual ICollection<Skill> Skills { get; set; }

        public Candidate()
        {
            Skills = new HashSet<Skill>();
        }
    }

}
