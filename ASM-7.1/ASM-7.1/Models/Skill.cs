using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASM_7._1.Models
{
    [Table("Skill")]
    public class Skill
    {
        [Key]
        public int SkillNo { get; set; }

        [Required, StringLength(100)]
        public string SkillName { get; set; }

        public virtual ICollection<Candidate> Candidates { get; set; }
    }
}
