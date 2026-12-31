using System;
using System.Collections.Generic;
using System.Text;
using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync();
    Task<bool> CreateAsync(CreateProductDto dto);
}
