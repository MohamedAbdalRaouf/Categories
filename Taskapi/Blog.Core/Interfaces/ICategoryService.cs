using Blog.Core.DTos;
using Blog.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Core.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllAsync();
       
        Task<Category> GetByIdAsync(int id);
       
        Task<Category> CreateAsync(CategoryDTo category); 
     
        Task<bool> UpdateAsync(int id, CategoryDTo category);
        Task<bool> UpdateAsync(CategoryDTo category);
        
        Task<bool> DeleteAsync(int id);
    }
}
