using System;
using System.Collections.Generic;
using System.Text;
using Gamma.Data.Entities;

namespace Gamma.Business.Models.DTO
{
    public class ProductSelection
    {
        public ProductSelection()
        {
            SelectedProducts = new List<ProductItem>();
        }

        public ProductCategory Category { get; set; }

        public List<ProductItem> SelectedProducts { get; }
    }
}
