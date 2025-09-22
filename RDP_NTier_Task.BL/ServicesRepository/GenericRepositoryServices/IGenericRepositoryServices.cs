using RDP_NTier_Task.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RDP_NTier_Task.BL.ServicesRepository.GenericRepositoryServices
{
    public interface IGenericRepositoryServices<Tentity,Trequest,Tresponse> where Tentity : BaseModel
    {
        public List<Tresponse> GetAll();
        public Tresponse GetById(int id);
        public int Delete(int id);
        public int Update(Trequest entityRequest,int id);
        public int Create(Trequest requestEntity);
        public int RemoveAll();
        
        
    }
}
