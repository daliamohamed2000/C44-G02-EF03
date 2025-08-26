using System.ComponentModel.DataAnnotations;

namespace EFcoreA2.Models
{
    internal class Stud_Course
    {
        public int stud_ID { get; set; }
        public Student Student { get; set; } = null!;
        public int Course_ID { get; set; }
        public Course Course { get; set; } = null!;
        [Range(0, 100)]
        public int? Grade { get; set; }
    }
}
