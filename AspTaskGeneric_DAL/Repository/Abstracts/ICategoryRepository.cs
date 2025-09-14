using AspTaskGeneric_Domain.Entities.Concretes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AspTaskGeneric_DAL.Repository.Abstracts;

public interface ICategoryRepository : IGenericRepository<Category>
{
    public Task<Category?> GetCategoryByNameAsync(string name);
}
