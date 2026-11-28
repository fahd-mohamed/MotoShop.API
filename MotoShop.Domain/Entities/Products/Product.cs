using MotoShop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace MotoShop.Domain.Entities.Products
{
    public class Product : BaseEntity<Guid>
    { 
        public string Name { get; private set; } = null!;

        public string Description { get; private set; } = null!;

        public decimal Price { get; private set; }

        public int StockQuantity { get; private set; }

        public string? PictureUrl { get; private set; }

        public bool IsActive { get; private set; }

        public int BrandId { get; set; } //FK
        public ProductBrand Brand { get; set; }

        public int TypeId { get; set; } //FK
        public ProductType Type { get; set; }

        public Guid CategoryId { get; private set; }

        public Category Category { get; private set; } = null!;
    }
}
