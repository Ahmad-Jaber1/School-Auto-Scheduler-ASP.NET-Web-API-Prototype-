using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entities
{
    public class LessonsPerSubjectByGrade
    {
        public int SubjectId { get; set; }
        public int GradeId { get; set;}

        public int NumberOfLessons { get; set; }

        public Grade ?Grade { get; set; }
        public Subject? Subject { get; set; }
    }
}
