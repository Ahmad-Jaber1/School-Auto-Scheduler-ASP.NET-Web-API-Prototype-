using AutoMapper;
using Entities.Dto;
using Entities.Entities;
using Entities.Exceptions;
using Repository.Interfaces;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class SubjectService : ISubjectService
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public SubjectService(IRepositoryManager repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ICollection<GetSubjectDto>> GetSubjectsAsync()
        {
            var subjects = await _repository.Subject().GetSubjectsAsync();
            var subjectsDto = _mapper.Map<ICollection<GetSubjectDto>>(subjects);
            return subjectsDto;
        }

        public async Task<GetSubjectDto> GetSubjectAsync(int id)
        {
           var subject = await _repository.Subject().GetSubjectAsync(id);
            if (subject is null) { throw new NotFoundSubjectException($"Not found a Subject with Id: {id} ---- in GetSubjectAsync in SubjectService "); }

            var subjectDto = _mapper.Map<GetSubjectDto>(subject);

            return subjectDto;
        }

        
    }
}

