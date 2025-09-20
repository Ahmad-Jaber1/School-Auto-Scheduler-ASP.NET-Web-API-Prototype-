using Entities.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class GradeRepository : BaseRepository<Grade> , IGradeRepository
    {
        public GradeRepository(SchoolDbContext dbContext) : base(dbContext) { }

        public async Task<ICollection<Grade>> GetGradesAsync()
        {
            return await GetAll().Include(x=>x.Teachers).Include(x=>x.Sections).ToListAsync();
        }

        public async Task<Grade> GetGradeAsync(int id)
        {
            var grade =  GetByCondition(x => x.Id == id).Include(x=>x.Teachers).Include(x=>x.Sections).Include(x=>x.LessonsPerSubjectByGrades).ThenInclude(x=>x.Subject).FirstOrDefault();
            return grade;
        }

        
    }
}
