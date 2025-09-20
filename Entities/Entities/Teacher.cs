using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entities
{
    public class Teacher
    {

        public int Id { get; set; }
        public string Name { get; set; }

        public int TeachingLoad { get; set; } = 20;

        public int SubjectId { get; set; }

        public ICollection<Schedule> Schedules { get; set; }


        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
        public ICollection<Section> Sections { get; set; } = new List<Section>();
        public Subject Subject { get; set; }

    }
}
