using Entities.Dto;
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
    public class TeacherRepository : BaseRepository<Teacher> , ITeacherRepository
    {
        public TeacherRepository(SchoolDbContext dbContext) : base(dbContext) { }

        

        public void CreateTeacher(Teacher teacher)
        {
            Create(teacher);
            
        }

        public  void UpdateTeacher(Teacher teacher)
        {
            Update(teacher);
        }

        public async Task<Teacher> GetTeacherAsync(int id)
        {
            var teacher = await GetByCondition(x => x.Id==id).Include(x => x.Subject).Include(x=>x.Sections).Include(x=>x.Grades).FirstOrDefaultAsync();
            return teacher; 
        }


        public async Task<ICollection<Teacher>> GetTeachersAsync()
        {
            var teachers = await GetAll().Include(x=>x.Grades).Include(x=>x.Sections).Include(x=>x.Subject).ToListAsync();
            return teachers; 
        }


        public  void DeleteTeacher(Teacher teacher)
        {
            Delete(teacher);
            
        }

        public async Task DeleteAllTeacher()
        {
            var teachers = await GetTeachersAsync();
            foreach(var teacher in teachers)
                DeleteTeacher(teacher);
        }
    }
}

