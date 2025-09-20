using Entities.Dto;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IGradeService
    {
        Task<ICollection<GetGradeDto>> GetGradesAsync();
        Task<GetGradeDto> GetGradeByConditionAsync(int id );
    }
}
