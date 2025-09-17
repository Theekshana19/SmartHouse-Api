using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using SmartHouse.Application.Data;
using SmartHouse.Application.Interfaces;
using SmartHouse.Domain.Models.DBModels;
using SmartHouse.Domain.Models.DTOs;

namespace SmartHouse.Infrastructure.Services
{
    public class RunOutLogService : IRunOutLogService
    {
        private readonly IRunOutLogRepository _repo;
        private readonly ApplicationDbContext _context;
        private readonly HttpClient _httpClient;

        public RunOutLogService(IRunOutLogRepository repo, ApplicationDbContext context, HttpClient httpClient)
        {
            _repo = repo;
            _context = context;
            _httpClient = httpClient;
        }

        public async Task<ItemRunOutLogDto> LogRunOutAsync(CreateRunOutLogDto dto, Guid userId)
        {
            // 1. Create the run-out log entry
            var log = new ItemRunOutLog
            {
                ItemId = dto.ItemId,
                QuantityBought = dto.QuantityBought,
                RunOutDate = dto.RunOutDate,
                UserId = userId
                 // will be updated below if AI responds
            };

            await _repo.CreateAsync(log); // Save run-out log first

            // 2. Fetch the corresponding item
            var item = await _context.Items.FindAsync(dto.ItemId);
            if (item != null)
            {
                item.Quantity = 0;
                item.LowStockThreshold = 0;
                item.Status = ItemStatus.OutOfStock; // or use ItemStatus.OutOfStock if defined

                _context.Items.Update(item);

                var names = _context.Items.Include(i => i.Category)
                    .Include(i => i.Location)
                    .Where(i => i.Id == dto.ItemId)
                    .Select(i => new { CategoryName = i.Category.Name , LocationName = i.Location.Name })
                    .FirstOrDefault();


                // 3. Try calling the AI prediction API
                try
                {
                    var requestPayload = new PredictionRequestDto
                    {
                        Quantity = dto.QuantityBought,
                        ItemName = item.Name,
                        Category = names.CategoryName,
                        Location = names.LocationName
                    };

                    Console.WriteLine($"📤 Sent to AI: {System.Text.Json.JsonSerializer.Serialize(requestPayload)}");

                    var jsonContent = System.Text.Json.JsonSerializer.Serialize(requestPayload);

                    var response = await _httpClient.PostAsJsonAsync("http://localhost:8000/predict-days", requestPayload);

                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
                        if (result != null && result.TryGetValue("predicted_days", out int predictedDays))
                        {
                            log.PredictedRunOutDate = dto.RunOutDate.AddDays(predictedDays);
                            Console.WriteLine($"✅ AI predicted {predictedDays} days → {log.PredictedRunOutDate}");
                        }
                        else
                        {
                            Console.WriteLine("❌ AI did not return a 'predicted_days' field.");
                        }
                    }
                    else
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"❌ AI prediction failed: {response.StatusCode} - {error}");
                    }


                }
                catch (Exception ex)
                {
                    Console.WriteLine($"AI prediction error: {ex.Message}");
                }

                await _context.SaveChangesAsync();
            }

            // ✅ MAP entity to DTO before returning
            return new ItemRunOutLogDto
            {
                Id = log.Id,
                ItemId = log.ItemId,
                QuantityBought = log.QuantityBought,
                RunOutDate = log.RunOutDate,
                PredictedRunOutDate = log.PredictedRunOutDate,
                UserId = log.UserId
            };

        }

        public async Task<List<ItemRunOutLogDto>> GetRunOutLogsAsync(Guid itemId, Guid userId)
        {
            // ✅ MAP list of entities to DTOs
            var logs = await _repo.GetLogsByItemAsync(itemId, userId);
            return logs.Select(log => new ItemRunOutLogDto
            {
                Id = log.Id,
                ItemId = log.ItemId,
                QuantityBought = log.QuantityBought,
                RunOutDate = log.RunOutDate,
                PredictedRunOutDate = log.PredictedRunOutDate,
                UserId = log.UserId
            }).ToList();

        }
    }
}