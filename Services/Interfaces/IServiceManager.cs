using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IServiceManager
    {
        public IGradeService GradeService();
        public ISubjectService SubjectService();
        public ITeacherService TeacherService();

        public ISectionService SectionService();
        public ILessonsService LessonsService();
        public IGenerateScheduleService GenerateScheduleService();
    }
}
