using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFcoreA2.Models
{
    internal class Student
    {
        [Key]
        public int ID { get; set; }
        [Required]
        [MaxLength(50)]
        public string FName { get; set; } = null!;
        [Required]
        [MaxLength(50)]
        public string LName { get; set; } = null!;
        [MaxLength(150)]
        public string? Address { get; set; }
        [Required]
        [Range(18, 60)]
        public int Age { get; set; }
        [Required]
        [ForeignKey("Department")]
        public int Dep_Id { get; set; }
        public Department? Department { get; set; }
        public ICollection<Stud_Course> Stud_Courses { get; set; } = new List<Stud_Course>();
    }
}
