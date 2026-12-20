using IMS.Models.Products;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace IMS.Models
{
    public class Category
    {

        public int Id { get; set; }//Primary Key

        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(100,ErrorMessage = "Category name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;


        public ICollection<Product> Products { get; set; } = new List<Product>();
    }

}
