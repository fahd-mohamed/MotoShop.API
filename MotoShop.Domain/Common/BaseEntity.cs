using System;
using System.Collections.Generic;
using System.Text;

namespace MotoShop.Domain.Common
{
    public class BaseEntity<TKey>
    {
        public TKey Id { get; set; } = default!;
        public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    }
    
}