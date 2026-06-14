using FoodOrdering.API.DTOs;
using FoodOrdering.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrdering.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FoodItemsController : ControllerBase
    {
        private readonly IFoodItemService _service;

        public FoodItemsController(IFoodItemService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.GetAllFoodItemsAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _service.GetFoodItemByIdAsync(id);
            if (item == null)
                return NotFound($"Food item {id} not found.");
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create(FoodItemCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _service.AddFoodItemAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.FoodId }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, FoodItemCreateDto dto)
        {
            var result = await _service.UpdateFoodItemAsync(id, dto);
            if (result == null)
                return NotFound($"Food item {id} not found.");
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteFoodItemAsync(id);
            if (!result)
                return NotFound($"Food item {id} not found.");
            return Ok($"Food item {id} deleted successfully.");
        }

        // Search by name
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string name)
        {
            var items = await _service.SearchByNameAsync(name);
            return Ok(items);
        }

        // Filter by category
        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var items = await _service.GetByCategoryAsync(categoryId);
            return Ok(items);
        }
    }
}