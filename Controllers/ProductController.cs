using InMemoryProductApi.Models;
using InMemoryProductApi.Services;
using InMemoryProductApi.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace InMemoryProductApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // GET all
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_productService.GetAll());
        }

        // GET by id
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _productService.GetById(id);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        // 🔹 POST using DTO
        [HttpPost]
        public IActionResult Create(CreateProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price
            };

            var created = _productService.Add(product);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // 🔹 PUT using DTO
        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price
            };

            var updated = _productService.Update(id, product);

            if (!updated)
                return NotFound();

            return Ok(product);
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _productService.Delete(id);

            if (!deleted)
                return NotFound();

            return Ok("Product deleted successfully");
        }
    }
}