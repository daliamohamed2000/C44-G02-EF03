using System.ComponentModel.DataAnnotations;

namespace EFcoreA2.Models
{
    internal class Course_Inst
    {
        public int inst_ID { get; set; }
        public Instructor Instructor { get; set; } = null!;
        public int Course_ID { get; set; }
        public Course Course { get; set; } = null!;
        [Range(0, 10)]
        public int? evaluate { get; set; }
    }
}
