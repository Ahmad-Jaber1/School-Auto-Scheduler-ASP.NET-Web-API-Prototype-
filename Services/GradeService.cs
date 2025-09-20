using AutoMapper;
using Entities.Dto;
using Entities.Entities;
using Entities.Exceptions;
using Repository;
using Repository.Interfaces;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Services
{
    public class GradeService : IGradeService
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public GradeService(IRepositoryManager repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ICollection<GetGradeDto>> GetGradesAsync()
        {
            var grades= await _repository.Grade().GetGradesAsync();
            
            var gradesDto = _mapper.Map<ICollection<GetGradeDto>>(grades);
            return gradesDto;
        }

        public async Task<GetGradeDto> GetGradeByConditionAsync(int id)
        {

            
            var grade = await _repository.Grade().GetGradeAsync(id);
            if (grade is null) { throw new NotFoundGradeException($"Not found any Grade with Id: {id} ---- in GetGradeByConditionAsync in GradeService "); }
            var gradeDto = _mapper.Map<GetGradeDto>(grade);
            return gradeDto;
        }
    }
}
