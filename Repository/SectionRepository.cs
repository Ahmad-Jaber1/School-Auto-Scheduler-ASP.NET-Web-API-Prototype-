using Entities.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class SectionRepository : BaseRepository<Section> , ISectionRepository
    {
        public SectionRepository(SchoolDbContext dbContext):base(dbContext) { }

        public void CreateSection(Section section)
        {
            Create(section);
        }
        public async Task<Section> GetSectionAsync(int id )
        {
            var section = await GetByCondition(x=>x.Id == id).Include(x=>x.Teachers).FirstOrDefaultAsync();
            return section; 
        }
        public async Task<ICollection<Section>> GetSectionsAsync()
        {
            var sections = await GetAll().Include(x => x.Teachers).ToListAsync();
            return sections;
        }

        public void DeleteSection(Section section )
        {
            Delete(section);
            
        }

        public async Task DeleteAllSection()
        {
            var sections = await GetSectionsAsync();
            foreach (var section in sections)
                DeleteSection(section);
        }
    }
}
