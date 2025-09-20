using AspTaskGeneric_DAL.Repository.Abstracts;
using AspTaskGeneric_Domain.Entities.Concretes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AspTaskGeneric_DAL.Repository.Concretes
{
    public class ProductRepository: GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(StoreAppDbContext context) : base(context)
        {
        }

    }
}
