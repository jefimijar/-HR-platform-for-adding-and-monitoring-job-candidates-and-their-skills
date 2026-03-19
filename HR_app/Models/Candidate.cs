using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR_app.Models
{
    public class Candidate
    {
        [Key]
        public int Id { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        public required string Name { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        public required string ContactNumber { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        [EmailAddress]
        public required string Email { get; set; }

        public ICollection<Skill> Skills { get; set; } = new List<Skill>();

    }
}
