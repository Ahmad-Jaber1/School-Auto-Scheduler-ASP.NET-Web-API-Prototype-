using Entities.Dto;
using Microsoft.AspNetCore.Mvc;
using Presentation.Action_Filtters;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubjectController :ControllerBase
    {
        private readonly IServiceManager _service;

        public SubjectController(IServiceManager service) 
        { 
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSubjects()
        {
            var subjects = await (_service.SubjectService().GetSubjectsAsync());
             
            return Ok(subjects);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetSubjectById(int id )
        {
            var subject = await _service.SubjectService().GetSubjectAsync(id);
            return Ok(subject);
        }

        [HttpPost]
        [Route("lesson")]
        [IsValidActionFiltter]
        public async Task<IActionResult> AddLessons([FromBody] CreateLessonsDto lessonDto)
        {

            await _service.LessonsService().AddLessons(lessonDto);
            return Ok();
        }

        [HttpGet]
        [Route("lesson/{gradeId}/{subjectId}")]
        public async Task<IActionResult> GetLessons(int subjectId , int gradeId)
        {
            var lesson = await _service.LessonsService().GetLessonAsync(subjectId, gradeId);
            return Ok(lesson);
        }

        [HttpGet]
        [Route("lesson")]
        public async Task<IActionResult> GetAllLessons()
        {
            var lessons = await _service.LessonsService().GetAllLessonsAsync();
            return Ok(lessons);
        }
    }
}
