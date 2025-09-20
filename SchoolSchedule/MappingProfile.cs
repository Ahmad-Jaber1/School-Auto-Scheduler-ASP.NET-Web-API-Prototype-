using AutoMapper;
using Entities.Dto;
using Entities.Entities;

namespace SchoolSchedule
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            
            CreateMap<CreateTeacherDto, Teacher>();
            CreateMap<Teacher, GetTeacherDto>()
                .ForMember(dest => dest.gradesIds , opt => opt.MapFrom(src => src.Grades.Select(g=> g.Id).ToList()));
            
            CreateMap<Grade, GetGradeDto>()
                .ForMember(dest => dest.Teachers , opt => opt.MapFrom(src => src.Teachers.Select(x=>x.Id).ToList()))
                .ForMember(dest => dest.Sections , opt => opt.MapFrom(src => src.Sections.Select(x=>x.Id).ToList()));

            CreateMap<Subject, GetSubjectDto>()
                .ForMember(dest => dest.Teachers, opt => opt.MapFrom(src => src.Teachers.Select(x => x.Id).ToList()));


            CreateMap<CreateSectionDto, Section>();
            CreateMap<Section, GetSectionDto>()
                .ForMember(dest=>dest.Teachers , opt=>opt.MapFrom(src=>src.Teachers.Select(x=>x.Id).ToList()));

            CreateMap<CreateLessonsDto, LessonsPerSubjectByGrade>();
                
            CreateMap<LessonsPerSubjectByGrade, GetLessonDto>();
        }
    }
}
