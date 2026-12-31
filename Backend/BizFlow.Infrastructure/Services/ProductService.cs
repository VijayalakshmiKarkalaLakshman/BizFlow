using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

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

    public async Task<bool> CreateAsync(CreateProductDto createProductDto)
    {
        bool exist = await bizFlowDbContext.Products.AnyAsync(p => p.ProductCode == createProductDto.Code);
        if (exist)
        {
            return false;
        }

        var product = new Product
        {
            ProductCode = createProductDto.Code,
            ProductName = createProductDto.Name,
            Unit = createProductDto.Unit,
            SellingPrice = createProductDto.SellingPrice,
            CategoryId = createProductDto.CategoryId,
            IsActive = true
        };

        bizFlowDbContext.Products.Add(product);
        await bizFlowDbContext.SaveChangesAsync();
        return true;

    }
}
