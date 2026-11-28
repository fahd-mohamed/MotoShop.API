using MotoShop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace MotoShop.Domain.Entities.Products
{
    public class ProductBrand : BaseEntity<Guid>
    {
        public string Name { get; set; } = null!;
    }
}
  