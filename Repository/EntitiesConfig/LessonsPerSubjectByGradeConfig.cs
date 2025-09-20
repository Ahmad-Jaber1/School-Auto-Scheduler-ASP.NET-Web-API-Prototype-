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
    public class LessonsPerSubjectByGradeConfig : IEntityTypeConfiguration<LessonsPerSubjectByGrade>
    {
        public void Configure(EntityTypeBuilder<LessonsPerSubjectByGrade> builder)
        {
            builder.HasKey(l => new{l.SubjectId,l.GradeId });
            builder.Property(l => l.NumberOfLessons).HasColumnType
                ("int");


            builder.HasOne(l => l.Subject).WithMany(s => s.LessonsPerSubjectByGrades).HasForeignKey(l => l.SubjectId).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(l => l.Grade).WithMany(g => g.LessonsPerSubjectByGrades).HasForeignKey(l => l.GradeId).OnDelete(DeleteBehavior.NoAction);
            builder.ToTable("Lessons Per Subject By Grade");
            
        }
    }
}
