using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SmartHouse.Application.Interfaces;
using SmartHouse.Domain.Models.DTOs;

namespace SmartHouseApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private readonly IItemService _itemService;
        private readonly ICategoryService _categoryService;
        private readonly ILocationService _locationService;

        public ItemsController(
            IItemService itemService,
            ICategoryService categoryService,
            ILocationService locationService)
        {
            _itemService = itemService;
            _categoryService = categoryService;
            _locationService = locationService;
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<ItemDto>>> GetItems(Guid userId)
        {


            var items = await _itemService.GetItemsAsync(userId);
            return Ok(items);
        }

        [HttpGet("{id}/{userId}")]
        public async Task<ActionResult<ItemDto>> GetItem(Guid id)
        {
            try
            {
                var item = await _itemService.GetItemByIdAsync(id);
                return Ok(item);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost("{userId}")]
        public async Task<IActionResult> CreateItem([FromBody] CreateItemDto createItemDto, Guid userId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var createdItem = await _itemService.CreateItemAsync(createItemDto, userId);
                return Ok(createdItem);
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating item: {ex.Message}");
                return StatusCode(500, new { message = "An error occurred while creating the item." });
            }
        }

        [HttpPut("{id}/{userId}")]
        public async Task<IActionResult> UpdateItem(Guid id, [FromBody] UpdateItemDto updateItemDto, Guid userId)
        {
            try
            {
                var updateditem = await _itemService.UpdateItemAsync(id, updateItemDto, userId);
                return Ok(updateditem);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}/{userId}")]
        public async Task<IActionResult> DeleteItem(Guid id, Guid userId)
        {
            try
            {
                await _itemService.DeleteItemAsync(id, userId);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}