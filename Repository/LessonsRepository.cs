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
    public class LessonsRepository : BaseRepository<LessonsPerSubjectByGrade> , ILessonsRepository
    {
        public LessonsRepository(SchoolDbContext dbContext) : base(dbContext) { }

        public void AddNumberOfLessons(LessonsPerSubjectByGrade lessons)
        {
            Create(lessons);
        }

        public async Task<LessonsPerSubjectByGrade> GetLessonForSubject(int subjectId, int gradeId)
        {
            var lessons = await GetByCondition(x => x.SubjectId == subjectId && x.GradeId == gradeId).Include(x => x.Grade).Include(x => x.Subject).FirstOrDefaultAsync();

            return lessons;
        }

        public async Task<ICollection<LessonsPerSubjectByGrade>> GetAllLessonsAsync()
        {
            var lessons = await GetAll().Include(x=>x.Grade).Include(x=>x.Subject).ToListAsync();

            return lessons;
        }


        public async Task DeleteAllLesson()
        {
            var lessons = await GetAllLessonsAsync();
            foreach (var lesson in lessons)
            {
                Delete(lesson);
            }
        }
    }
}
