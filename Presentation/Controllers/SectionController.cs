using Entities.Dto;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Route ("api/[controller]")]
    public class SectionController : ControllerBase
    {
        private readonly IServiceManager _service;

        public SectionController(IServiceManager serive)
        {
            _service = serive;
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task <IActionResult> GetSectionById(int id)
        {
            var section = await _service.SectionService().GetSectionAsync(id);
            return Ok(section);
        }

        [HttpGet]
        
        public async Task<IActionResult> GetAllSections()
        {
            var sections = await _service.SectionService().GetSectionsAsync();
            return Ok(sections);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSection([FromBody]CreateSectionDto sectionDto)
        {
           await _service.SectionService().CreateSection(sectionDto);

            return Ok(sectionDto);

        }

        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> DeleteSection(int id)
        {
            await _service.SectionService().DeleteSection(id);
            return Ok();
        }

    }
}
