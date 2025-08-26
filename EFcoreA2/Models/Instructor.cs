using System.ComponentModel.DataAnnotations;

namespace EFcoreA2.Models
{
    internal class Instructor
    {
        public int ID { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
        [Range(1, int.MaxValue)]
        public decimal Salary { get; set; }
        [MaxLength(150)]
        public string? Address { get; set; }
        [Range(1, int.MaxValue)]
        public decimal HourRateBouns { get; set; }
        [Required]
        public int Dept_ID { get; set; }
        public Department Department { get; set; } = null!;
        public Department? HeadOf { get; set; }
        public ICollection<Course_Inst> Course_Insts { get; set; } = new List<Course_Inst>();
    }
}
