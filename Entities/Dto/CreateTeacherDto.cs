using Entities.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Dto
{
    public class CreateTeacherDto
    {

        [Required]
        public string Name { get; set; }
        [Required]
        public int? TeachingLoad { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int? SubjectId { get; set; }
        [Required]
        
        public List<int> GradesIds { get; set; } 
        

    }
}
