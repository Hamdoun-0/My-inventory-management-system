using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace IMS.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
       

        public int CategoryId {  get; set; }// foreign Key
        public Category Category { get; set; } //navigate from a PRODUCT object TO its CATEGORY object.
    }
}
