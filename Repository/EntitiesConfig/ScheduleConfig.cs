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
    public class ScheduleConfig : IEntityTypeConfiguration<Schedule>
    {
        public void Configure(EntityTypeBuilder<Schedule> builder)
        {
            builder.HasKey(x => new { x.Day ,x.LessonNumber,x.TeacherId ,x.SectionId});

            builder.Property(se => se.Day)
                  .IsRequired();

            builder.Property(se => se.LessonNumber)
                   .IsRequired();


            builder.HasOne(x => x.Teacher).WithMany(x => x.Schedules).HasForeignKey(x=>x.TeacherId);
            builder.HasOne(x => x.Section).WithMany(x => x.Schedules).HasForeignKey(x=>x.SectionId);
        }
    }
}
