
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SampleWebApiAutomapperDi.Dtos;
using SampleWebApiAutomapperDi.Entities;
using SampleWebApiAutomapperDi.Services;


namespace SampleWebApiAutomapperDi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {

        public readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
        {
            var products = await _service.GetAllAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            var product = await _service.GetByIdAsync(id);
            if(product == null) return NotFound();
            return Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult<ProductDto>> Create(ProductDto productDto)
        {
            
            var product = await _service.AddAsync(productDto);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProductDto productDto)
        {
            var result = await _service.UpdateAsync(id, productDto);

            return result == true ? NoContent() : NotFound();

        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);

            return deleted == true ? NoContent() : NotFound();
        }
    }
}
