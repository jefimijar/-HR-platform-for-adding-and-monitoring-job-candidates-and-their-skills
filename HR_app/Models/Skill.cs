using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR_app.Models
{
    public class Skill
    {
        [Key]
        public int Id { get; set; }

        [Column(TypeName = "nvarchar(100)")]
        public required string Name { get; set; }

        public ICollection<Candidate> Candidates { get; set; } = new List<Candidate>();
    }
}
