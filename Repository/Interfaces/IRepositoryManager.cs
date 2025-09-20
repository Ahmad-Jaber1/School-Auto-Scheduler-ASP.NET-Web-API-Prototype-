using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IRepositoryManager
    {
        public IGradeRepository Grade();
        public ISubjectRepository Subject();
        public ITeacherRepository Teacher();
        public ISectionRepository Section();
        public ILessonsRepository Lessons() ;

        public IScheduleRepository Schedule();
        public Task SaveAsync();
        public void Clear();
    }
}
