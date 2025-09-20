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
    public class LessonsService : ILessonsService
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public LessonsService(IRepositoryManager repository , IMapper mapper) 
        {
            _repository = repository;
            _mapper = mapper;
        }

        

        public async Task AddLessons(CreateLessonsDto lessonsDto)
        {

            var subject = await _repository.Subject().GetSubjectAsync(lessonsDto.SubjectId);
            if (subject is null) { throw new NotFoundSubjectException($"Not found a Subject with Id: {lessonsDto.SubjectId} ---- in GetSubjectAsync in LessonService "); }

            var grade = await _repository.Grade().GetGradeAsync(lessonsDto.GradeId);
            if (grade is null) { throw new NotFoundGradeException($"Not found any Grade with Id: {lessonsDto.GradeId} ---- in GetSubjectAsync in LessonService "); }


            var lesson = _mapper.Map<LessonsPerSubjectByGrade>(lessonsDto);
            

            lesson.Subject = subject;
            lesson.Grade = grade;
            
             _repository.Lessons().AddNumberOfLessons(lesson);
            await _repository.SaveAsync();

        }

        public async Task<GetLessonDto> GetLessonAsync(int subjectId , int gradeId)
        {
            var lesson = await _repository.Lessons().GetLessonForSubject(subjectId, gradeId);
            if (lesson is null) { throw new NotFoundGradeException($"Not found a Lesson with GradeId: {gradeId} and SubjectId: {subjectId} ---- in GetLessonAsync in LessonService "); }


            var lessonDto = _mapper.Map<GetLessonDto>(lesson);
            

            return lessonDto;
        }

        public async Task<ICollection<GetLessonDto>> GetAllLessonsAsync()
        {
            var lessons = await _repository.Lessons().GetAllLessonsAsync();
            var lessonsDto = _mapper.Map<ICollection<GetLessonDto>>(lessons);
            return lessonsDto;
        }
    }
}
