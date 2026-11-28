using MotoShop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace MotoShop.Domain.Entities
{
    public class Category : BaseEntity<Guid>
    {
        public string Name  { get; set; }
        public string Description { get; set; }

    }
}
