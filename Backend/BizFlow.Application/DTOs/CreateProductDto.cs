using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;


namespace BizFlow.Application.DTOs
{
    public class CreateProductDto
    {
        [Required, StringLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Unit { get; set; } = string.Empty;

        [Range(0, 1000000)]
        public decimal SellingPrice { get; set; }

        public int CategoryId { get; set; }
    }
}
