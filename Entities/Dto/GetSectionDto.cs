using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Dto
{
    public class GetSectionDto
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int GradeId { get; set; }

        public List<int> Teachers { get; set; }=new List<int>();
    }
}
