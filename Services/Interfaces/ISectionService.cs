using Entities.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface ISectionService
    {
        public Task<GetSectionDto> GetSectionAsync(int id);


        public Task<ICollection<GetSectionDto>> GetSectionsAsync();



        public  Task CreateSection(CreateSectionDto sectionDto);

        public Task DeleteSection(int id);


    }
}
