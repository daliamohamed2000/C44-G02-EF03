using EFcoreA2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFcoreA2.Configurations
{
    internal class Course_InstConfiguration : IEntityTypeConfiguration<Course_Inst>
    {
        public void Configure(EntityTypeBuilder<Course_Inst> builder)
        {
            builder.ToTable("Course_Inst");
            builder.HasKey(e => new { e.inst_ID, e.Course_ID });

            builder.HasOne(e => e.Instructor)
            .WithMany(i => i.Course_Insts)
            .HasForeignKey(e => e.inst_ID)
            .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Course)
            .WithMany(c => c.Course_Insts)
            .HasForeignKey(e => e.Course_ID)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
