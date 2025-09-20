using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Dto
{
    public class GetLessonDto
    {
        public int GradeId { get; set; }
        public int SubjectId { get; set; }
        
        public int NumberOfLessons { get; set; }
    }
}
