using Entities.Entities;
using Repository.EntitiesConfig;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class SchoolDbContext : DbContext
    {

        public SchoolDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Grade> Grades { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Section> Sections { get; set; }

        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<LessonsPerSubjectByGrade> LessonsPerSubjectByGrades { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SchoolDbContext).Assembly);

            
        }
    }
}
