using RDP_NTier_Task.DAL.DATA;
using RDP_NTier_Task.DAL.Models;
using RDP_NTier_Task.DAL.Repostry.GenericReporstry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RDP_NTier_Task.DAL.Repostry.ProductRepository
{
        public class ProductRepository : GenericRepository<Product>, IProductRepository
        {
            public ProductRepository(ApplicationDbContext context) : base(context)
            {
            }
        }
}
