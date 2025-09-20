using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entities
{
    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; }

        
        public ICollection<Teacher>? Teachers { get; set; } = new List<Teacher>();

        public ICollection<LessonsPerSubjectByGrade> ?LessonsPerSubjectByGrades { get; set; }=new List<LessonsPerSubjectByGrade>();


    }
}
