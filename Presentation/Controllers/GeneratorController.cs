using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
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
    public class GeneratorController :ControllerBase
    {
        private readonly IServiceManager _service;
        private readonly ILogger<GeneratorController> _logger;

        public GeneratorController(IServiceManager service,ILogger<GeneratorController> logger) 
        { 
            _service = service;
            _logger = logger;
        }


        [HttpGet]
        [Route("check")]
        public async Task<IActionResult> CheckIfCanGenerate() 
        {
            
            await _service.GenerateScheduleService().CheckIfCanGenerated();
            
            return Ok("YES, WE CAN DO IT!");
        
        }
        [HttpGet]
        [Route("generate")]
        public async Task<IActionResult> GenerateSchedule()
        {
            await _service.GenerateScheduleService().GenerateSchedule();
            return Ok("I GENERATED SCHEDULE SUCCESSFULLY!");
        }


        [HttpDelete]
        [Route("DeleteAll")]
        public async Task<IActionResult> DeleteAll()
        {
            await _service.GenerateScheduleService().DeleteAllAsync();
            return Ok("All is deleted!");
        }
    }
}
