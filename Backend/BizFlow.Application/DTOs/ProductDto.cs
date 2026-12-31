using System;
using System.Collections.Generic;
using System.Text;

namespace BizFlow.Application.DTOs;

public class ProductDto
{

   public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal SellingPrice { get; set; }
    

}
