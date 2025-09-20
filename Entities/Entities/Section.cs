using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entities
{
    public class Section
    {

        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<Schedule> Schedules { get; set; }

        public int GradeId { get; set; }
        public Grade Grade { get; set; }
        public ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();

    }
}
