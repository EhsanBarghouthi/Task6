using Azure;
using Mapster;
using RDP_NTier_Task.DAL.DTO.CategoryDTO;
using RDP_NTier_Task.DAL.Models;
using RDP_NTier_Task.DAL.Repostry.CategoryRepostry;
using RDP_NTier_Task.DAL.Repostry.GenericReporstry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RDP_NTier_Task.BL.ServicesRepository.GenericRepositoryServices
{
    public class GenericRepositoryServices<Tentity, Trequest, Tresponse> : IGenericRepositoryServices<Tentity, Trequest, Tresponse> where Tentity : BaseModel
    {
        private readonly IGenericRepository<Tentity> repository;

        public GenericRepositoryServices(IGenericRepository<Tentity> repository)
        {
            this.repository = repository;
        }

        public int Create(Trequest Trequest)
        {

            Tentity entity = Trequest.Adapt<Tentity>();
            int created = repository.Create(entity);
            return created;
        }

        public int Delete(int id)
        {
            int deleted = repository.Delete(id);
            return deleted;
        }

        public List<Tresponse> GetAll()
        {
            List<Tentity> listAll = repository.GetAll();
            List<Tresponse> TresponseList = listAll.Adapt<List<Tresponse>>();
            return TresponseList;
        }

        public Tresponse GetById(int id)
        {
            Tentity entity = repository.GetById(id);
            Tresponse entitytResponse = entity.Adapt<Tresponse>();
            return entitytResponse;
        }

        public int RemoveAll()
        {
            int removedAll = repository.RemoveAll();
            return removedAll;
        }

        public int Update(Trequest entityRequest, int id)
        {
            var entity = repository.GetById(id);

            if (entity is null) return 0; 

            var updatedEntity = entityRequest.Adapt(entity); // this to convert (i dont know what updated) .

            return repository.Update(updatedEntity);                                               
        }
    }
}
