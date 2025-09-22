using RDP_NTier_Task.DAL.DTO.RequestDTO;
using RDP_NTier_Task.DAL.DTO.ResponseDTO;
using RDP_NTier_Task.DAL.Models;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RDP_NTier_Task.DAL.Repostry.ProductRepository;
using RDP_NTier_Task.BL.General_Services;

namespace RDP_NTier_Task.BL.ServicesRepository.ProductServices
{
    public class ProductServices : IProductServices
    {
        private readonly IProductRepository repository;
        private readonly IFileService fileServices;
        private readonly string imageFolder ;

        public ProductServices(IProductRepository repository, IFileService fileServices)
        {
            this.repository = repository;
            this.fileServices = fileServices;

            imageFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/ProductImages");

        }


        public int Create(productRequest requestEntity)
        {
            // Save image and get file name
            string imageName = null;
            if (requestEntity.image != null)
            {
                imageName = fileServices.SaveFile(requestEntity.image, imageFolder);
            }

            // Map request DTO to Product entity
            var product = requestEntity.Adapt<Product>(); // <-- add parentheses
            product.image = imageName;

            // Save to database
            return repository.Create(product);
        }

        public int Delete(int id)
        {
            var product = repository.GetById(id);
            if (product is null) return 0;

            var result = fileServices.DeleteFile(product.image,imageFolder);
            if (result > 0) 
            {
                return repository.Delete(id);
            }
            return 0;
        }

        public List<productResponse> GetAll()
        {
            List<Product> products = repository.GetAll();
            if (products is null) return null;
            List<productResponse> productResponse = products.Adapt<List<productResponse>>();
            return productResponse;
        }


        public productResponse GetById(int id)
        {
            Product product = repository.GetById(id);
            if (product is null) return null;
            productResponse productResponse = product.Adapt<productResponse>();
            return productResponse;
        }

        public int RemoveAll()
        {
            List<Product> products = repository.GetAll();
            if (products.Count == 0) return 0;
            
            foreach(Product product in products)
            {
                if (!string.IsNullOrWhiteSpace(product.image))
                {
                    fileServices.DeleteFile(product.image, imageFolder);
                }
            }
            int result = repository.RemoveAll();
            return result;
        }


        public int Update(ProductUpdateRequest entityRequest, int id)
        {
            Product oldProduct = repository.GetById(id);
            if (oldProduct is null) return 0;

            string fileName;
            //for Image : 
            if (entityRequest.image is not null)
            {
                if (oldProduct.image != null) fileServices.DeleteFile(oldProduct.image, imageFolder);
                fileName = fileServices.SaveFile(entityRequest.image, imageFolder);
            }
            else
                fileName = oldProduct.image;

            // This will ignore nulls in the DTO and only update provided fields
            TypeAdapterConfig<ProductUpdateRequest, Product>
                .NewConfig()
                .IgnoreNullValues(true); // ignore null so we don’t overwrite DB values

            entityRequest.Adapt(oldProduct);

            oldProduct.Id = id;
            oldProduct.image = fileName;

            return repository.Update(oldProduct);
        }



        public int Update(productRequest entityRequest, int id)
        {
            throw new NotImplementedException();
        }
    }
}
