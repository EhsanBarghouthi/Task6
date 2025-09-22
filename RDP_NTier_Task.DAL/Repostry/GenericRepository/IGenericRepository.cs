using RDP_NTier_Task.DAL.DATA;
using RDP_NTier_Task.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RDP_NTier_Task.DAL.Repostry.GenericReporstry
{
    public interface IGenericRepository<Tentity> where Tentity : BaseModel
    {
        public Tentity GetById(int id);
        public List<Tentity> GetAll();
        public int Create(Tentity entity);
        public int Update(Tentity entity);
        public int Delete(int id);
        public int RemoveAll();

        
    }
}
