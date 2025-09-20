using Entities.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.EntitiesConfig
{
    public class GradeConfig : IEntityTypeConfiguration<Grade>
    {
        public void Configure(EntityTypeBuilder<Grade> builder)
        {
            builder.HasKey(g => g.Id);
            builder.Property(g => g.Id).ValueGeneratedOnAdd();
            builder.Property(g => g.Name).HasColumnType("VARCHAR(50)").IsRequired();

            builder.HasMany(g => g.Sections).WithOne(s => s.Grade).HasForeignKey(s => s.GradeId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(g => g.Teachers).WithMany(t => t.Grades)
                .UsingEntity<Dictionary<string, object>>
                (
                "TeacherForGrade",
                j => j.HasOne<Teacher>().WithMany().HasForeignKey("TeacherId"),
                j => j.HasOne<Grade>().WithMany().HasForeignKey("GradeId"),
                j =>
                {
                    j.HasKey("TeacherId", "GradeId");
                }

                );



            builder.ToTable("Grades");
            builder.HasData(GradesData());

        }



        private List<Grade> GradesData()
        {
            return new List<Grade>
            {
                new Grade{Id=1,Name="First grade"},
                new Grade{Id=2,Name="Second grade"},
                new Grade{Id=3,Name="Third grade"},
                new Grade{Id=4,Name="Fourth grade"},
                new Grade{Id=5,Name="Fifth grade"},
                new Grade{Id=6,Name="Sixth grade"},
                new Grade{Id=7,Name="Seventh grade"},
                new Grade{Id=8,Name="Eighth grade"},
                new Grade{Id=9,Name="Ninth grade"},
                new Grade{Id=10,Name="Tenth grade"},
                new Grade{Id=11,Name="First secondary grade"},
                new Grade{Id=12,Name="Second secondary grade"},

            };
        }
    }
}
