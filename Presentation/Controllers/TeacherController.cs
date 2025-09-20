using Entities.Dto;
using Entities.Entities;
using Microsoft.AspNetCore.Authorization;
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
    public class TeacherController : ControllerBase
    {

        private readonly IServiceManager _service;

        public TeacherController(IServiceManager service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllTeachers()
        {
            var teachers = await _service.TeacherService().GetTeachersAsync();
            return Ok(teachers);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetTeacherById(int id)
        {
            var teachers = await _service.TeacherService().GetTeacherAsync(id);

            return Ok(teachers);
        }

        [HttpPost]
        [IsValidActionFiltter]
        public async Task<IActionResult> CreateTeacher(CreateTeacherDto teacherDto)
        {

            await _service.TeacherService().CreateTeacher(teacherDto);
            return Ok(teacherDto);


        }

        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> DeleteTeacher(int id)
        {
            await _service.TeacherService().DeleteTeacherAsync(id);
            return Ok();
        }



    }
}
