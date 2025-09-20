using Entities.Dto;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface ILessonsRepository
    {
        public void AddNumberOfLessons(LessonsPerSubjectByGrade lessonsDto);
        public Task<LessonsPerSubjectByGrade> GetLessonForSubject(int subjectId, int gradeId);
        public Task<ICollection<LessonsPerSubjectByGrade>> GetAllLessonsAsync();
        public  Task DeleteAllLesson();
    }
}
