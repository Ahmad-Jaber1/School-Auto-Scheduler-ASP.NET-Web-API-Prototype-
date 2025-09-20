using Entities.Dto;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface ITeacherService
    {
        public Task<GetTeacherDto> GetTeacherAsync(int id);
        public Task CreateTeacher(CreateTeacherDto teacherDto);

        public Task<ICollection<GetTeacherDto>> GetTeachersAsync();
        public  Task DeleteTeacherAsync(int id);
    }
}
