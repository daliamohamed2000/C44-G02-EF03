using EFcoreA2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFcoreA2.Configurations
{
    internal class StudentConfigration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasOne(e => e.Department)
            .WithMany(d => d.Students)
            .HasForeignKey(e => e.Dep_Id)
            .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
