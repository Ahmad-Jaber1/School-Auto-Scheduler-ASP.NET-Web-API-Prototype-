using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface ISubjectRepository
    {
        public Task<ICollection<Subject>> GetSubjectsAsync();
        public Task<Subject> GetSubjectAsync(int id);

        
    }
}
