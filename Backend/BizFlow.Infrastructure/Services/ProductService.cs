using BizFlow.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using BizFlow.Application.Interfaces;
using BizFlow.Application.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BizFlow.Infrastructure.Services;

public class ProductService(BizFlowDbContext bizFlowDbContext) :IProductService
{
    public async Task<List<ProductDto>> GetAllAsync()
    {
        var products = await bizFlowDbContext.Products
            .Select(p => new ProductDto
            {
                Id = p.ProductId,
                Code = p.ProductCode,
                Name = p.ProductName,
                Category = p.Category!.CategoryName,
                Unit = p.Unit,
                SellingPrice = p.SellingPrice
            })
            .ToListAsync();

        return products;
    }
}
