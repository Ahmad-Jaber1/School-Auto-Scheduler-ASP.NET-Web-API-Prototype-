using Entities.Dto;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface ILessonsService
    {
        public Task AddLessons(CreateLessonsDto lessonsDto);
        public Task<GetLessonDto> GetLessonAsync(int subjectId, int gradeId);

        public Task<ICollection<GetLessonDto>> GetAllLessonsAsync();
    }
}
