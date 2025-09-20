using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entities
{
    public class Schedule
    {
        public DayOfWeek Day { get; set; }
        public int LessonNumber { get; set; }

        public int TeacherId { get; set; }
        public int SectionId { get; set; }

        public Teacher Teacher { get; set; }
        public Section Section { get; set; }
    }
}
