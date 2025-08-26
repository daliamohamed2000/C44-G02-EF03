using EFcoreA2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFcoreA2.Configurations
{
    internal class InstructorConfigration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.ToTable("Instructor").HasKey(e => e.ID);
            builder.Property(e => e.Salary).HasColumnType("decimal(10,2)").IsRequired();
            builder.Property(e => e.HourRateBouns).HasColumnType("decimal(10,2)").HasDefaultValue(0);

            builder.HasOne(e => e.Department)
            .WithMany(d => d.Instructors)
            .HasForeignKey(e => e.Dept_ID)
            .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
