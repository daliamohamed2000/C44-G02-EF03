namespace EFcoreA2.Models
{
    internal class Topic
    {
        public int ID { get; set; }
        public string Name { get; set; } = null!;
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
