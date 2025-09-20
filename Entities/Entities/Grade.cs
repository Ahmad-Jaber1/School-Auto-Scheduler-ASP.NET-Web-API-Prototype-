using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entities
{
    public class Grade
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<Section>? Sections { get; set; } = new List<Section>();
        public ICollection<Teacher>? Teachers { get; set; } = new List<Teacher>();
        

        public ICollection<LessonsPerSubjectByGrade>? LessonsPerSubjectByGrades { get; set; } = new List<LessonsPerSubjectByGrade>();
    }
}
