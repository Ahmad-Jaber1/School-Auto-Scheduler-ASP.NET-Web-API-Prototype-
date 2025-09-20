using Entities.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.EntitiesConfig
{
    public class SectionConfig : IEntityTypeConfiguration<Section>
    {
        public void Configure(EntityTypeBuilder<Section> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).ValueGeneratedOnAdd();
            builder.Property(s => s.Name).HasColumnType("VARCHAR(50)").IsRequired();

            builder.HasMany(s => s.Teachers).WithMany(t => t.Sections)
                 .UsingEntity<Dictionary<string, object>>(
                  "TeachersForEachSection", 
                j => j.HasOne<Teacher>().WithMany().HasForeignKey("TeacherId"),
                j => j.HasOne<Section>().WithMany().HasForeignKey("SectionId"),
                j =>
                {
                    j.HasKey("SectionId", "TeacherId"); 
                });








            builder.ToTable("Sections");

        }
    }
}
