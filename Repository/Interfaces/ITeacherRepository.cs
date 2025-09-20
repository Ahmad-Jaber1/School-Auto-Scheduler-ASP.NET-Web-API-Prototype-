using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface ITeacherRepository
    {
        public Task<Teacher> GetTeacherAsync(int id);
        public void CreateTeacher(Teacher teacher);
        public void UpdateTeacher(Teacher teacher);

        public  Task<ICollection<Teacher>> GetTeachersAsync();

        public void DeleteTeacher(Teacher teacher);
        public Task DeleteAllTeacher();
    }
}
