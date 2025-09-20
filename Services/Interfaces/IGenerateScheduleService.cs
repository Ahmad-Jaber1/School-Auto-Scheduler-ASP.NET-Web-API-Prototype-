using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IGenerateScheduleService
    {
        public  Task CheckIfCanGenerated();
        public Task GenerateSchedule();
        public Task DeleteAllAsync();
    }
}
