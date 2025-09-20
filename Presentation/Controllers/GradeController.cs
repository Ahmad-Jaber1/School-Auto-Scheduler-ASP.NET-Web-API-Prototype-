using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GradeController : ControllerBase
    {
        private readonly IServiceManager _service;

        public GradeController(IServiceManager service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllGrades()
        {
            var grades = await _service.GradeService().GetGradesAsync();
            
            
             
            return Ok(grades);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetGradeById(int id )
        {
            var grade = await _service.GradeService().GetGradeByConditionAsync(id);
            return Ok(grade);
        }
    }
}
