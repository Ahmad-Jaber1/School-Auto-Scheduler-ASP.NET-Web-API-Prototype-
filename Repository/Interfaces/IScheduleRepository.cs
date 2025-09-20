using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IScheduleRepository
    {

        public Task<List<Schedule>> GetScheduleTeacherById(int id);

        public Task<Schedule> GetScheduleAsync(int day, int lessonNumber, int sectionId);
        public void CreateSchedule(Schedule schedule);

    }
}
