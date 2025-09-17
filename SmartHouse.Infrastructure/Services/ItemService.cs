using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using SmartHouse.Application.Interfaces;
using SmartHouse.Domain.Models.DBModels;
using SmartHouse.Domain.Models.DTOs;

namespace ItemManagement.Application.Services;

public class ItemService : IItemService
{
    private readonly IItemRepository _itemRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ILocationRepository _locationRepository;

    public ItemService(
        IItemRepository itemRepository,
        ICategoryRepository categoryRepository,
        ILocationRepository locationRepository)
    {
        _itemRepository = itemRepository;
        _categoryRepository = categoryRepository;
        _locationRepository = locationRepository;
    }

    public async Task<IEnumerable<ItemDto>> GetItemsAsync(Guid userId)
    {
        var items = await _itemRepository.GetAllAsync()
            .Include(i => i.Category)
            .Include(i => i.Location)
            .Where(i => i.Category!.UserId == userId && i.Location!.UserId == userId)
            .ToListAsync();

        return items.Select(i => new ItemDto
        {
            Id = i.Id,
            Name = i.Name,
            Description = i.Description,
            CategoryId = i.CategoryId,
            CategoryName = i.Category?.Name,
            LocationId = i.LocationId,
            LocationName = i.Location?.Name,
            SerialNumber = i.SerialNumber,
            PurchaseDate = i.PurchaseDate,
            Price = i.Price,
            Status = i.Status,
            Model = i.Model,
            Manufacturer = i.Manufacturer,
            ImageUrl = i.ImageUrl,
            CreatedAt = i.CreatedAt,
            UpdatedAt = i.UpdatedAt,
            Quantity = i.Quantity,
            LowStockThreshold = i.LowStockThreshold
        });
    }

    public async Task<ItemDto> GetItemByIdAsync(Guid id)
    {
        var item = await _itemRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Item not found");

        // Include navigation properties
        await _itemRepository.GetAllAsync()
            .Include(i => i.Category)
            .Include(i => i.Location)
            .Where(i => i.Id == id)
            .FirstOrDefaultAsync();

        return new ItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Description = item.Description,
            CategoryId = item.CategoryId,
            CategoryName = item.Category?.Name,
            LocationId = item.LocationId,
            LocationName = item.Location?.Name,
            SerialNumber = item.SerialNumber,
            PurchaseDate = item.PurchaseDate,
            Price = item.Price,
            Status = item.Status,
            Model = item.Model,
            Manufacturer = item.Manufacturer,
            ImageUrl = item.ImageUrl,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            Quantity = item.Quantity,
            LowStockThreshold = item.LowStockThreshold
        };
    }

    public async Task<ItemDto> CreateItemAsync(CreateItemDto createItemDto, Guid userId)
    {
        // Validate category and location
        var category = await _categoryRepository.GetByIdAsync(createItemDto.CategoryId)
            ?? throw new KeyNotFoundException("Category not found");
        if (category.UserId != userId)
            throw new UnauthorizedAccessException("Category does not belong to the user");

        var location = await _locationRepository.GetByIdAsync(createItemDto.LocationId)
            ?? throw new KeyNotFoundException("Location not found");
        if (location.UserId != userId)
            throw new UnauthorizedAccessException("Location does not belong to the user");

        var item = new Item
        {
            Name = createItemDto.Name,
            Description = createItemDto.Description,
            CategoryId = createItemDto.CategoryId,
            LocationId = createItemDto.LocationId,
            SerialNumber = createItemDto.SerialNumber,
            PurchaseDate = createItemDto.PurchaseDate,
            Price = createItemDto.Price,
            Status = createItemDto.Status,
            Model = createItemDto.Model,
            Manufacturer = createItemDto.Manufacturer,
            ImageUrl = createItemDto.ImageUrl,
            UserId = userId,
            Quantity = createItemDto.Quantity,
            LowStockThreshold = createItemDto.LowStockThreshold,
        };

        await _itemRepository.CreateAsync(item);

        // Reload item with navigation properties
        var createdItem = await _itemRepository.GetByIdAsync(item.Id);
        await _itemRepository.GetAllAsync()
            .Include(i => i.Category)
            .Include(i => i.Location)
            .Where(i => i.Id == item.Id)
            .FirstOrDefaultAsync();

        return new ItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Description = item.Description,
            CategoryId = item.CategoryId,
            CategoryName = category.Name,
            LocationId = item.LocationId,
            LocationName = location.Name,
            SerialNumber = item.SerialNumber,
            PurchaseDate = item.PurchaseDate,
            Price = item.Price,
            Status = item.Status,
            Model = item.Model,
            Manufacturer = item.Manufacturer,
            ImageUrl = item.ImageUrl,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            Quantity = item.Quantity,
            LowStockThreshold = item.LowStockThreshold
        };
    }

    public async Task<ItemDto> UpdateItemAsync(Guid id, UpdateItemDto updateItemDto, Guid userId)
    {
        if (updateItemDto == null)
        {
            throw new ValidationException("UpdateItemDto cannot be null.");
        }

        // Fetch the existing item
        var item = await _itemRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Item not found");

        // Verify item belongs to the user
        var currentCategory = await _categoryRepository.GetByIdAsync(item.CategoryId)
            ?? throw new KeyNotFoundException("Current category not found");
        if (currentCategory.UserId != userId)
        {
            throw new UnauthorizedAccessException("Item does not belong to the user.");
        }

        // Update only provided fields
        if (updateItemDto.Name != null)
        {
            if (string.IsNullOrWhiteSpace(updateItemDto.Name))
            {
                throw new ValidationException("Name cannot be empty.");
            }
            item.Name = updateItemDto.Name;
        }

        if (updateItemDto.Description != null)
        {
            item.Description = updateItemDto.Description;
        }

        if (updateItemDto.CategoryId != null)
        {
            var category = await _categoryRepository.GetByIdAsync(updateItemDto.CategoryId)
                ?? throw new KeyNotFoundException("Category not found");
            if (category.UserId != userId)
            {
                throw new UnauthorizedAccessException("Category does not belong to the user.");
            }
            item.CategoryId = updateItemDto.CategoryId;
        }

        if (updateItemDto.LocationId != null)
        {
            var location = await _locationRepository.GetByIdAsync(updateItemDto.LocationId)
                ?? throw new KeyNotFoundException("Location not found");
            if (location.UserId != userId)
            {
                throw new UnauthorizedAccessException("Location does not belong to the user.");
            }
            item.LocationId = updateItemDto.LocationId;
        }

        if (updateItemDto.SerialNumber != null)
        {
            item.SerialNumber = updateItemDto.SerialNumber;
        }

        if (updateItemDto.PurchaseDate != null)
        {
            item.PurchaseDate = updateItemDto.PurchaseDate;
        }

        if (updateItemDto.Price != null)
        {
            if (updateItemDto.Price < 0)
            {
                throw new ValidationException("Price cannot be negative.");
            }
            item.Price = updateItemDto.Price;
        }

        if (updateItemDto.Status != null)
        {
            item.Status = updateItemDto.Status.Value;
        }

        if (updateItemDto.Model != null)
        {
            item.Model = updateItemDto.Model;
        }

        if (updateItemDto.Manufacturer != null)
        {
            item.Manufacturer = updateItemDto.Manufacturer;
        }

        if (updateItemDto.ImageUrl != null)
        {
            item.ImageUrl = updateItemDto.ImageUrl;
        }
        if (updateItemDto.Description != null)
        {
            item.Description = updateItemDto.Description;
        }
        if (updateItemDto.Quantity != null)
        {
            item.Quantity = updateItemDto.Quantity;
        }
        if (updateItemDto.LowStockThreshold != null)
        {
            item.LowStockThreshold = updateItemDto.LowStockThreshold;
        }


        // Update timestamp
        item.UpdatedAt = DateTime.UtcNow;

        // Perform the update
        await _itemRepository.UpdateAsync(item);

        // Fetch the updated item to include CategoryName and LocationName
        var updatedItem = await _itemRepository.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Failed to retrieve updated item.");

        // Return ItemDto
        return new ItemDto
        {
            Id = updatedItem.Id,
            Name = updatedItem.Name,
            Description = updatedItem.Description,
            CategoryId = updatedItem.CategoryId,
            CategoryName = updatedItem.Category?.Name,
            LocationId = updatedItem.LocationId,
            LocationName = updatedItem.Location?.Name,
            SerialNumber = updatedItem.SerialNumber,
            PurchaseDate = updatedItem.PurchaseDate,
            Price = updatedItem.Price,
            Status = updatedItem.Status,
            Model = updatedItem.Model,
            Manufacturer = updatedItem.Manufacturer,
            ImageUrl = updatedItem.ImageUrl,
            CreatedAt = updatedItem.CreatedAt,
            UpdatedAt = updatedItem.UpdatedAt,
            Quantity = updatedItem.Quantity,
            LowStockThreshold = updatedItem.LowStockThreshold
        };
    }

    public async Task DeleteItemAsync(Guid id, Guid userId)
    {
        var item = await _itemRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Item not found");

        await _itemRepository.DeleteAsync(id);
    }
}