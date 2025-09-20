using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Dto
{
    public class GetTeacherDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TeachingLoad { get; set; }
        public int SubjectId { get; set; }
        public List<int> gradesIds { get; set; } = new List<int>();
        
    }
}
