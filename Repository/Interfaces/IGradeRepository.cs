using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IGradeRepository
    {
        public  Task<ICollection<Grade>> GetGradesAsync();
        public Task<Grade> GetGradeAsync(int id );
    }
}
