using Microsoft.EntityFrameworkCore;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class RepositoryManager : IRepositoryManager
    {
       private readonly IGradeRepository _grade;
        private readonly ISubjectRepository _subject;
        private readonly ITeacherRepository _teacher;
        private readonly SchoolDbContext _dbContext;
        private readonly ILessonsRepository _lessons;
        private readonly ISectionRepository _section;
        private readonly IScheduleRepository _schedule;

        public RepositoryManager(SchoolDbContext dbContext,IGradeRepository grad , ISubjectRepository subject , ITeacherRepository teacher , ISectionRepository section,ILessonsRepository lessons, IScheduleRepository schedule)
        {
            _grade = grad;
            _subject = subject;
            _teacher = teacher;
            _section = section;
            _dbContext = dbContext;
            _lessons=lessons;
            _schedule = schedule;
        }

        public IGradeRepository Grade() => _grade;
        public ISubjectRepository Subject() => _subject;
        public ITeacherRepository Teacher() => _teacher;
        public ISectionRepository Section() => _section; 
        public ILessonsRepository Lessons() => _lessons;
        public IScheduleRepository Schedule() => _schedule;
        public async Task SaveAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
        public  void Clear()
        {

              _dbContext.ChangeTracker.Clear();

        }



    }
}
