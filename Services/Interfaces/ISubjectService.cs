using Entities.Dto;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface ISubjectService
    {
        Task<ICollection<GetSubjectDto>> GetSubjectsAsync();
        public Task<GetSubjectDto> GetSubjectAsync(int id);
    }
}
