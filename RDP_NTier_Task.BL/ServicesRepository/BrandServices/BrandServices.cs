using Mapster;
using RDP_NTier_Task.BL.General_Services;
using RDP_NTier_Task.DAL.DTO.RequestDTO;
using RDP_NTier_Task.DAL.DTO.ResponseDTO;
using RDP_NTier_Task.DAL.Models;
using RDP_NTier_Task.DAL.Repostry.GenericReporstry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RDP_NTier_Task.BL.ServicesRepository.BrandServices
{
    public class BrandServices : IBrandServices
    {
        private readonly IGenericRepository<Brand> repository;
        private readonly IFileService fileService;
        private readonly string folderPath;

        public BrandServices(IGenericRepository<Brand> repository, IFileService fileService)
        {
            this.repository = repository;
            this.fileService = fileService;

            folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/BrandImages");
        }

        public int Create(BrandRequest requestEntity)
        {
            // Save image and get file name
            string imageName = null;
            if (requestEntity.BrandImage != null)
            {
                imageName = fileService.SaveFile(requestEntity.BrandImage, folderPath);
            }

            // Map request DTO to Product entity
            var brandEntity = requestEntity.Adapt<Brand>(); // <-- add parentheses
            brandEntity.BrandImage = imageName;

            // Save to database
            return repository.Create(brandEntity);
        }

        public int Delete(int id)
        {
            Brand brand = repository.GetById(id);

            if (brand is null)
            {
                return 0;
            }

            // delete image : 
            var result = fileService.DeleteFile(brand.BrandImage, folderPath);
            if (result == 1)
            {
                return repository.Delete(id);
            }
            return 0;
        }


        public List<BrandResponse> GetAll()
        {
            List<Brand> brands = repository.GetAll();
            List<BrandResponse> brandResponses = brands.Adapt<List<BrandResponse>>();
            return brandResponses;
        }

        public BrandResponse GetById(int id)
        {
            Brand brand = repository.GetById(id);
            if (brand is not null)
            {
                BrandResponse brandResponse = brand.Adapt<BrandResponse>();
                return brandResponse;
            }
            else
                return null;

        }

        public int RemoveAll()
        {
            List<Brand> brands = repository.GetAll();
            if (brands.Count > 0)
            {
                foreach (Brand brand in brands)
                {
                    fileService.DeleteFile(brand.BrandImage, folderPath);
                }
                var result = repository.RemoveAll();

                if (result > 0)
                {
                    return result;
                }
                return 0;
            }
            return 0;
        }

        public int Update(BrandUpdateRequest entityRequest, int id)
        {
            var brand = repository.GetById(id);
            if (brand is null || entityRequest is null)
                return 0;

            // If a new image was uploaded
            if (entityRequest.BrandImage is { Length: > 0 }
                    && entityRequest.BrandImage is not null)
            {
                // delete the old image if exists
                if (!string.IsNullOrWhiteSpace(brand.BrandImage))
                {
                    fileService.DeleteFile(brand.BrandImage, folderPath);
                }

                // save new file
                string fileName = fileService.SaveFile(entityRequest.BrandImage, folderPath);
                brand.BrandImage = fileName;
            }

            // update name only if provided
            if (!string.IsNullOrWhiteSpace(entityRequest.BrandName))
                brand.BrandName = entityRequest.BrandName;

            // make sure id stays consistent
            brand.Id = id;

            return repository.Update(brand);
        }

        public int Update(BrandRequest entityRequest, int id)
        {
            throw new NotImplementedException();
        }
    }
}
