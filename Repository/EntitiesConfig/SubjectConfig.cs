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
    public class SubjectConfig : IEntityTypeConfiguration<Subject>
    {
        public void Configure(EntityTypeBuilder<Subject> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).ValueGeneratedOnAdd();
            builder.Property(s => s.Name).HasColumnType("varchar(25)").IsRequired();

            builder.ToTable("Subjects");


            builder.HasData(SubjectData());
        }

        private List<Subject> SubjectData()
        {
            return new List<Subject> 
            { 
                new Subject{Id=1,Name="Mathematics"},
                new Subject{Id=2,Name="Arabic"},
                new Subject{Id=3,Name="English"},
                new Subject{Id=4,Name="Islamic Religion"},
                new Subject{Id=5,Name="Physics"},
                new Subject{Id=6,Name="Chemistry"},
                new Subject{Id=7,Name="Biology"},
                new Subject{Id=8,Name="Geology"},
                new Subject{Id=9,Name="Art"},
                new Subject{Id=10,Name="Sports"}

            };
        }
    }
}
