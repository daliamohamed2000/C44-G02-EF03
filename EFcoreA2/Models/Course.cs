using System.ComponentModel.DataAnnotations;

namespace EFcoreA2.Models
{
    internal class Course
    {
        public int ID { get; set; }
        [Range(1, int.MaxValue)]
        public int Duration { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public int Top_ID { get; set; }
        public Topic Topic { get; set; } = null!;
        public ICollection<Stud_Course> Stud_Courses { get; set; } = new List<Stud_Course>();
        public ICollection<Course_Inst> Course_Insts { get; set; } = new List<Course_Inst>();
    }
}