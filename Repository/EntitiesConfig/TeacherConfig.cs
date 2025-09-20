using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entities;

namespace Repository.EntitiesConfig
{
    public class TeacherConfig : IEntityTypeConfiguration<Teacher>
    {
        public void Configure(EntityTypeBuilder<Teacher> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).ValueGeneratedOnAdd();
            builder.Property(s => s.Name).HasColumnType("VARCHAR(50)").IsRequired();
            builder.Property(t => t.TeachingLoad).HasColumnType("INT");

            builder.HasOne(t => t.Subject).WithMany(s => s.Teachers).HasForeignKey(t => t.SubjectId).OnDelete(DeleteBehavior.Cascade);
            

            builder.ToTable("Teachers");

        }
    }
}