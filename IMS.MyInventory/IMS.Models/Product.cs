using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace IMS.Models
{
    public class Product
    {
        public int Id { get; set; } // primarykey (for proudctVariant)
        public string Name { get; set; } = string.Empty;
       

        public int CategoryId {  get; set; }// foreign Key

        //navigate from a PRODUCT object TO its CATEGORY object.
        public Category? Category { get; set; } 

        //collection of variants for a certain product
        public ICollection<ProductVariant> ProductVariants { get; set; }
        = new List<ProductVariant>();
        
        //collection of Images for certain product
        public ICollection<ProductImage> ProductImages { get; set; }
        =new List<ProductImage>();

        public ICollection<ProductOption> Options{ get; set; }
         = new List<ProductOption>();


    }
}
