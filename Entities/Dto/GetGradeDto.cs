using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Dto
{
    public class GetGradeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<int> Sections { get; set; } = new List<int>();
        public List<int> Teachers { get; set; } = new List<int>();

    }
}
