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
    public  class ScheduleRepository : BaseRepository<Schedule> , IScheduleRepository
    {
        public ScheduleRepository(SchoolDbContext context):base(context) { }



        public async Task<List<Schedule>> GetScheduleTeacherById (int id)
        {
            var schedule =  await GetByCondition(x => x.TeacherId == id)
                .Include(x => x.Section).Include(x => x.Teacher)
                .OrderByDescending(x=>x.Day).ToListAsync();
            return schedule;
            

            

        } 

        public async Task<Schedule> GetScheduleAsync(int day , int lessonNumber , int sectionId)
        {
            var lessonInSchedule = await GetByCondition(x =>  (int)x.Day==day && x.LessonNumber == lessonNumber && x.SectionId == sectionId)
               .Include(x=>x.Section).Include(x=>x.Teacher).FirstOrDefaultAsync();

            return lessonInSchedule; 

        }

        public void CreateSchedule(Schedule schedule)
        {
            
            Create(schedule);
        }
    }
}
