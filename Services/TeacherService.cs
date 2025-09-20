using AutoMapper;
using Entities.Dto;
using Entities.Entities;
using Entities.Exceptions;
using Repository.Interfaces;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class TeacherService : ITeacherService
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public TeacherService(IRepositoryManager repository, IMapper mapper) 
        { 
            _repository = repository;
            _mapper=mapper;
        }
        public async Task CreateTeacher(CreateTeacherDto teacherDto)
        {
           var teacher = _mapper.Map<Teacher>(teacherDto);
            var subject =await _repository.Subject().GetSubjectAsync(teacher.SubjectId);
            subject.Teachers.Add(teacher);
            var grades =await _repository.Grade().GetGradesAsync();

            
            foreach(var gradeId in teacherDto.GradesIds)
            {
                var grade = grades.Where(x => x.Id == gradeId).FirstOrDefault();
                if (grade != null)
                {
                    grade.Teachers.Add(teacher);
                }
            }

            _repository.Teacher().CreateTeacher(teacher);
            await _repository.SaveAsync();

        }

        

        public async Task<GetTeacherDto> GetTeacherAsync(int id)
        {
            var teacher = await _repository.Teacher().GetTeacherAsync(id);
            if (teacher is null) { throw new NotFoundTeacherException($"Not found a Teacher with Id: {id} ---- in GetTeacherAsync in TeacherService "); }

            var teacherDto = _mapper.Map<GetTeacherDto>(teacher);
            
            return teacherDto;
        }

        public async Task<ICollection<GetTeacherDto>> GetTeachersAsync()
        {
            var teachers=await _repository.Teacher().GetTeachersAsync();
            if (teachers is null) { throw new NotFoundTeacherException($"Not found any Teacher in Teachers Table ---- in GetTeachersAsync in TeacherService "); }

            var teachersDto = _mapper.Map<ICollection<GetTeacherDto>>(teachers);
            return teachersDto;
        }


        public async Task DeleteTeacherAsync(int id)
        {
            var teacher = await _repository.Teacher().GetTeacherAsync(id);
            if (teacher is null) { throw new NotFoundTeacherException($"Not found a Teacher with Id: {id} ---- in GetTeacherAsync in TeacherService "); }

            _repository.Teacher().DeleteTeacher(teacher);
            await _repository.SaveAsync();
        }
    }
}
