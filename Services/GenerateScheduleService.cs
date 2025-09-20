using Entities.Exceptions;
using Microsoft.Extensions.Logging;
using Repository.Interfaces;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class GenerateScheduleService : IGenerateScheduleService
    {
        private readonly IRepositoryManager _repository;
        private readonly ILogger<GenerateScheduleService> _logger;

        public GenerateScheduleService(IRepositoryManager repository, ILogger<GenerateScheduleService>logger) 
        {
            _repository=repository;
            _logger=logger;
        }

        public async Task CheckIfCanGenerated()
        {
             _logger.LogInformation("I am in CheckIfCanGenerated \"Service\"  now ");
            var subjects = await _repository.Subject().GetSubjectsAsync();
            if(subjects is null)
            {
                throw new NotFoundSubjectException($"Not found Subjects ---- in CheckIfCanGenerated in GenerateScheduleService" );
            }

            foreach (var subject in subjects)
            {
                if (subject.LessonsPerSubjectByGrades == null || subject.LessonsPerSubjectByGrades.Count() == 0)
                    continue;
                   // throw new NotFoundLessonException($"Not found Lessons for {subject.Name} --- in CheckIfCanGenerated in GenerateScheduleService ");
                
                var gradeIds =  subject.LessonsPerSubjectByGrades.Select(x => x.GradeId).ToList();
                
                var teachers = subject.Teachers;
                if (teachers is null || teachers.Count()==0)
                    throw new NotFoundTeacherException($"Not found Teachers for {subject.Name} ---- in CheckIfCanGenerated in GenerateScheduleService");

                
                

                var grades = await _repository.Grade().GetGradesAsync();
                grades = grades.Where(x => gradeIds.Contains(x.Id)).ToList();

                
                var OrderedGradesByTeacherCount = grades.Where(x=>x.Teachers != null && x.Teachers.Count > 0).OrderByDescending
                              (x => x.Teachers.Intersect(teachers).Count());

                var OrderedTeachersByGradeCountAndByTeachingLoad = teachers.OrderByDescending(x => x.Grades.Count())
                    .ThenByDescending(x => x.TeachingLoad);


                foreach (var grade in OrderedGradesByTeacherCount)
                {
                    var teacher = OrderedTeachersByGradeCountAndByTeachingLoad.Where
                        (x => x.Grades.Contains(grade));

                    if (teacher is null || teacher.Count() == 0)
                    {
                        throw new NotFoundTeacherException($"We cant found teachers for {grade.Name} for {subject.Name}--- in CheckIfCanGenerated in GenerateScheduleService");
                    }


                    var sections = grade.Sections;
                    if(sections is null ||sections.Count() == 0) { continue; }
                    foreach(var section in sections)
                    {
                        var FirstValidTeacher = teacher.Where(x => x.TeachingLoad >= subject.LessonsPerSubjectByGrades
                        .Where(y => y.GradeId == grade.Id).Select(z => z.NumberOfLessons).FirstOrDefault()).FirstOrDefault();

                        if (FirstValidTeacher is null) throw new NotFoundTeacherException($"I cant found teacher for {section.Name},to {subject.Name} , and this mean we cant generate the schedule");
                        section.Teachers.Add(FirstValidTeacher);
                        FirstValidTeacher.TeachingLoad -= subject.LessonsPerSubjectByGrades
                        .Where(y => y.GradeId == grade.Id).Select(z => z.NumberOfLessons).FirstOrDefault();
                    }
                }






            }

           
        }
        public async Task DeleteAllAsync()
        {
            await _repository.Section().DeleteAllSection();
            await _repository.Teacher().DeleteAllTeacher();
            await _repository.Lessons().DeleteAllLesson();

            await _repository.SaveAsync();
        }




        public async Task GenerateSchedule()
        {
            await CheckIfCanGenerated();
            await _repository.SaveAsync();

            var teachers = await _repository.Teacher().GetTeachersAsync();
            

            foreach (var teacher in teachers)
            {
                var sections = teacher.Sections;
                //var schedule = await _repository.Schedule().GetScheduleTeacherById(teacher.Id);

                foreach(var section in sections)
                {
                    //schedule =  schedule.Where(x => x.SectionId == section.Id).ToList();
                    var lessons = await _repository.Lessons().GetLessonForSubject(teacher.SubjectId, section.GradeId);
                    int stillLessonsMustAdd = lessons.NumberOfLessons;
                    

                    for (int i = 1; i < 6 && stillLessonsMustAdd > 0; i++)
                    {

                        // first: schedule is null in beginning ,second, you must check if the teacher is free and the section is free ;
                        
                        for(int j = 1; j < 7 && stillLessonsMustAdd>0; j++)
                        {
                            _logger.LogWarning($"Now I Will Check If There Is Any lesson in {(DayOfWeek)i}, and in {j}lessons, for section{section.Name}");
                            var IsExist = await _repository.Schedule().GetScheduleAsync(i, j, section.Id) == null;
                            if (IsExist)
                            {
                                _repository.Schedule().CreateSchedule(new Entities.Entities.Schedule 
                                
                                { LessonNumber = j , Teacher = teacher , Section = section , SectionId = section.Id , TeacherId = teacher.Id , Day = (Entities.DayOfWeek)(i) });

                                await _repository.SaveAsync();

                                stillLessonsMustAdd--;
                                break; 
                            }

                            else
                            {
                                _logger.LogWarning($"Schedule already exists for Day: {(DayOfWeek)i}, LessonNumber: {j}, SectionId: {section.Id}");
                            }
                            



                        }
                        if (i == 5 && stillLessonsMustAdd > 0) i = 0;
                        
                    }





                }









            }




        }



    }

}
