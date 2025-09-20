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
    public class SubjectRepository : BaseRepository<Subject> , ISubjectRepository
    {
        public SubjectRepository(SchoolDbContext dbContext) : base(dbContext) { }

    public async Task<ICollection<Subject>> GetSubjectsAsync()
    {
        return await GetAll().Include(x=>x.Teachers).Include(x=>x.LessonsPerSubjectByGrades).ToListAsync();
    }

        public async Task<Subject> GetSubjectAsync(int id)
        {
            var subject = await GetByCondition(x => x.Id == id).Include(x=>x.Teachers).Include(x => x.LessonsPerSubjectByGrades).ThenInclude(X=>X.Grade).FirstOrDefaultAsync();
            return subject;
        }

        
}
}
