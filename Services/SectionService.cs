using AutoMapper;
using Entities.Dto;
using Entities.Entities;
using Entities.Exceptions;
using Repository.Interfaces;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class SectionService :ISectionService
    {
        private readonly IMapper _mapper;
        private readonly IRepositoryManager _repository;

        public SectionService(IMapper mapper, IRepositoryManager repository) 
        { 
            _mapper=mapper;
            _repository =repository;
        }


        public async Task<GetSectionDto> GetSectionAsync(int id)
        {
            var section = await _repository.Section().GetSectionAsync(id);
            var sectionDto = _mapper.Map<GetSectionDto>(section);
            return sectionDto;
        }

        public async Task<ICollection<GetSectionDto>> GetSectionsAsync()
        {
            var sections = await _repository.Section().GetSectionsAsync();
            if (sections is null) { throw new NotFoundTeacherException($"Not found any Sections  ---- in GetSectionsAsync in SectionService "); }

            var sectionsDto = _mapper.Map<ICollection<GetSectionDto>>(sections);
            return sectionsDto;
        }


        public async Task CreateSection(CreateSectionDto sectionDto)
        {
            var section = _mapper.Map<Section>(sectionDto);
            _repository.Section().CreateSection(section);
            await _repository.SaveAsync();
        }

        public async Task DeleteSection(int id)
        {
           var section = await _repository.Section().GetSectionAsync(id);
            if (section is null) { throw new NotFoundSectionException($"Not found a Section with Id: {id} ---- in DeleteSection in SectionService "); }

            _repository.Section().DeleteSection(section);
            await _repository.SaveAsync();

        }
    }
}
