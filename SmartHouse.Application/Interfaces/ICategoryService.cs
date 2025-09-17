using SmartHouse.Domain.Models.DTOs;

namespace SmartHouse.Application.Interfaces
{
    public interface ICategoryService
    {
        Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto categoryDto, Guid userId);
        Task<CategoryDto?> GetCategoryByIdAsync(Guid id, Guid userId);
        Task<IEnumerable<CategoryDto>> GetCategoriesByUserIdAsync(Guid userId);
        Task<CategoryDto> UpdateCategoryAsync(Guid id, UpdateCategoryDto categoryDto, Guid userId);
        Task<bool> DeleteCategoryAsync(Guid id, Guid userId);
        Task<bool> CategoryExistsByNameAsync(string name, Guid userId);
    }
}
