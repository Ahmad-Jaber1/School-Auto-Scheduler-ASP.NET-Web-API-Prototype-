using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Dto
{
    public class CreateLessonsDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int GradeId { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int SubjectId {  get; set; }

        [Required]
        [Range(1,int.MaxValue)]
        public int NumberOfLessons { get; set; }
    }
}
