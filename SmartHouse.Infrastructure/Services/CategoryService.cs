using System.ComponentModel.DataAnnotations;
using SmartHouse.Application.Interfaces;
using SmartHouse.Domain.Models.DBModels;
using SmartHouse.Domain.Models.DTOs;
using SmartHouse.Infrastructure.Interfaces;

namespace SmartHouse.Infrastructure.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUserRepository _userRepository;

        public CategoryService(
            ICategoryRepository categoryRepository,
            IUserRepository userRepository)
        {
            _categoryRepository = categoryRepository;
            _userRepository = userRepository;
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto categoryDto, Guid userId)
        {

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new ValidationException("User not found");
            }

            bool exists = await _categoryRepository.ExistsByNameForUserAsync(categoryDto.Name, userId);
            if (exists)
            {
                throw new ValidationException("A category with this name already exists");
            }

            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = categoryDto.Name,
                Description = categoryDto.Description,
                Color = categoryDto.Color,
                Icon = categoryDto.Icon,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            var createdCategory = await _categoryRepository.CreateAsync(category);

            return new CategoryDto
            {
                Id = createdCategory.Id,
                Name = createdCategory.Name,
                Description = createdCategory.Description,
                Color = createdCategory.Color,
                Icon = createdCategory.Icon,
                CreatedAt = createdCategory.CreatedAt,
                UpdatedAt = createdCategory.UpdatedAt
            };
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(Guid id, Guid userId)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            if (category == null || category.UserId != userId)
            {
                return null;
            }

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                Color = category.Color,
                Icon = category.Icon,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            };
        }

        public async Task<IEnumerable<CategoryDto>> GetCategoriesByUserIdAsync(Guid userId)
        {
            var categories = await _categoryRepository.GetByUserIdAsync(userId);

            return categories.Select(category => new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                Color = category.Color,
                Icon = category.Icon,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            });
        }

        public async Task<CategoryDto> UpdateCategoryAsync(Guid id, UpdateCategoryDto categoryDto, Guid userId)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            if (category == null)
            {
                throw new ValidationException("Category not found");
            }

            if (category.UserId != userId)
            {
                throw new ValidationException("You don't have permission to update this category");
            }

            // Check if new name conflicts with existing categories
            if (category.Name != categoryDto.Name)
            {
                bool exists = await _categoryRepository.ExistsByNameForUserAsync(categoryDto.Name, userId);
                if (exists)
                {
                    throw new ValidationException("A category with this name already exists");
                }
            }

            // Update category
            category.Name = categoryDto.Name;
            category.Description = categoryDto.Description;
            category.Color = categoryDto.Color;
            category.Icon = categoryDto.Icon;
            category.UpdatedAt = DateTime.UtcNow;

            // Save changes
            var updatedCategory = await _categoryRepository.UpdateAsync(category);

            // Return DTO
            return new CategoryDto
            {
                Id = updatedCategory.Id,
                Name = updatedCategory.Name,
                Description = updatedCategory.Description,
                Color = updatedCategory.Color,
                Icon = updatedCategory.Icon,
                CreatedAt = updatedCategory.CreatedAt,
                UpdatedAt = updatedCategory.UpdatedAt
            };
        }

        public async Task<bool> DeleteCategoryAsync(Guid id, Guid userId)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            if (category == null)
            {
                return false;
            }

            if (category.UserId != userId)
            {
                return false;
            }

            return await _categoryRepository.DeleteAsync(id);
        }

        public async Task<bool> CategoryExistsByNameAsync(string name, Guid userId)
        {
            return await _categoryRepository.ExistsByNameForUserAsync(name, userId);
        }
    }
}
