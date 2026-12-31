using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BizFlow.Domain.Entities;

namespace BizFlow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IProductService productService) : ControllerBase
    {
      
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await productService.GetAllAsync();
            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDto dto)
        {
            bool created = await productService.CreateAsync(dto);
            if (!created)
            {
                return Conflict("Product Already Created!!");
            }

            return StatusCode(201);
        }
    }
}
