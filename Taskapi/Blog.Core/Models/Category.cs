using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Core.Models
{
    public class Category
    {
       
        [Key]
        public int CategoryId { get; set; }
        [Required(ErrorMessage = "Category Name Is Required")]
        [StringLength(100, MinimumLength = 3)] 
        
        public string Name { get; set; }

        
    }
}
