using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SmartHouse.Application.Interfaces;
using SmartHouse.Domain.Models.DTOs;

namespace SmartHouseApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }


        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetCategories(Guid userId)
        {
            var categories = await _categoryService.GetCategoriesByUserIdAsync(userId);
            return Ok(categories);
        }


        [HttpGet("{id}/{userId}")]
        public async Task<IActionResult> GetCategory(Guid id, Guid userId)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id, userId);

            if (category == null)
            {
                return NotFound(new { message = "Category not found" });
            }

            return Ok(category);
        }


        [HttpPost("{userId}")]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto categoryDto, Guid userId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var createdCategory = await _categoryService.CreateCategoryAsync(categoryDto, userId);
                return Ok(createdCategory);
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // Log the exception here
                return StatusCode(500, new { message = "An error occurred while creating the category." });
            }
        }


        [HttpPut("{id}/{userId}")]
        public async Task<IActionResult> UpdateCategory(Guid id, [FromBody] UpdateCategoryDto categoryDto, Guid userId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var updatedCategory = await _categoryService.UpdateCategoryAsync(id, categoryDto, userId);
                return Ok(updatedCategory);
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // Log the exception here
                return StatusCode(500, new { message = "An error occurred while updating the category." });
            }
        }

        [HttpDelete("{id}/{userId}")]
        public async Task<IActionResult> DeleteCategory(Guid id, Guid userId)
        {
            try
            {
                var result = await _categoryService.DeleteCategoryAsync(id, userId);

                if (!result)
                {
                    return NotFound(new { message = "Category not found or you don't have permission to delete it." });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                // Log the exception here
                return StatusCode(500, new { message = "An error occurred while deleting the category." });
            }
        }


        [HttpGet("name-exists/{name}")]
        public async Task<IActionResult> CheckNameExists(string name)
        {
            try
            {
                var userId = GetUserId();
                var exists = await _categoryService.CategoryExistsByNameAsync(name, userId);
                return Ok(exists);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while checking the category name." });
            }
        }


        /// <exception cref="UnauthorizedAccessException">If user ID is not found or invalid</exception>
        private Guid GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedAccessException("User ID not found or invalid");
            }
            return userId;
        }
    }
}
