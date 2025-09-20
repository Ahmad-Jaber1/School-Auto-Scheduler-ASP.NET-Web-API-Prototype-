using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.Interfaces;
namespace Services
{
    public class ServiceManager : IServiceManager
    {
        readonly IGradeService _gradeService;
        private readonly ISubjectService _subjectService;
        private readonly ITeacherService _teacherService;
        private readonly ISectionService _sectionService;
        private readonly ILessonsService _lessonsService;
        private readonly IGenerateScheduleService _generateService;

        public ServiceManager(IGradeService grade, ISubjectService subject , ITeacherService teacher , ISectionService section , ILessonsService lessons, IGenerateScheduleService generate)
        {
            _gradeService = grade;
            _subjectService = subject;
            _teacherService = teacher;
            _sectionService = section;
            _lessonsService = lessons;
            _generateService = generate;

        }
        public IGradeService GradeService()
        {
            return _gradeService;
        }

        public ISubjectService SubjectService()
        {
            return _subjectService;
        }

        public ITeacherService TeacherService()
        {
            return _teacherService;
        }

        public ISectionService SectionService() => _sectionService;
        public ILessonsService LessonsService() => _lessonsService;

        public IGenerateScheduleService GenerateScheduleService() => _generateService;
    }
}
