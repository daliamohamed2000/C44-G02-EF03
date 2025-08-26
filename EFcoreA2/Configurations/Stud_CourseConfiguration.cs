using EFcoreA2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFcoreA2.Configurations
{
    internal class Stud_CourseConfiguration : IEntityTypeConfiguration<Stud_Course>
    {
        public void Configure(EntityTypeBuilder<Stud_Course> builder)
        {
            builder.ToTable("Stud_Course");
            builder.HasKey(e => new { e.stud_ID, e.Course_ID });

            builder.HasOne(e => e.Student)
            .WithMany(s => s.Stud_Courses)
            .HasForeignKey(e => e.stud_ID)
            .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Course)
            .WithMany(c => c.Stud_Courses)
            .HasForeignKey(e => e.Course_ID)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
