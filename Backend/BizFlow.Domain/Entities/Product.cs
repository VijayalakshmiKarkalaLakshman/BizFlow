using System;
using System.Collections.Generic;
using System.Text;

namespace BizFlow.Domain.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;

        public string Unit { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int ReorderLevel { get; set; }
        public bool IsActive { get; set; } = true;
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

       
    }
}
