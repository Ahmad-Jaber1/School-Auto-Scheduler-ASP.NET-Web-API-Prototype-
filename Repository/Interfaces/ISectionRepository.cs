using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Repository.Interfaces
{
    public interface ISectionRepository
    {
        public void CreateSection(Section section);


        public Task<Section> GetSectionAsync(int id);


        public Task<ICollection<Section>> GetSectionsAsync();
        public void DeleteSection(Section section);
        public  Task DeleteAllSection();


    }
}
