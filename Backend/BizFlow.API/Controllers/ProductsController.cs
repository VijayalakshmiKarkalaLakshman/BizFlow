using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BizFlow.Application.Interfaces;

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
    }
}
