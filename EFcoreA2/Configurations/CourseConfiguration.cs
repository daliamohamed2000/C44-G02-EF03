using EFcoreA2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFcoreA2.Configurations
{
    internal class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("Course").HasKey(e => e.ID);
            builder.Property(e => e.Duration).IsRequired();
            builder.Property(e => e.Name).IsRequired().HasMaxLength(100);
            builder.HasIndex(e => e.Name).IsUnique();
            builder.Property(e => e.Description).HasMaxLength(255);

            builder.Property(e => e.Top_ID).IsRequired();
            builder.HasOne(e => e.Topic)
            .WithMany(t => t.Courses)
            .HasForeignKey(e => e.Top_ID)
            .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
