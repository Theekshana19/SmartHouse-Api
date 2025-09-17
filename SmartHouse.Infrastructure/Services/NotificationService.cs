using SmartHouse.Application.Interfaces;

namespace SmartHouse.Infrastructure.Services
{
    public class NotificationService
    {
        private readonly IItemRepository _itemRepository;
        private readonly IEmailService _emailService;

        public NotificationService(IItemRepository itemRepository, IEmailService emailService)
        {
            _itemRepository = itemRepository;
            _emailService = emailService;
        }

        //public async Task CheckLowStockAsync(Guid userId)
        //{
        //    var items = await _itemRepository.GetItemsAsync(userId);
        //    foreach (var item in items)
        //    {
        //        if (item.Quantity <= item.LowStockThreshold)
        //        {
        //            await _emailService.SendEmailAsync(
        //                userId.ToString(), // Replace with user email
        //                "Low Stock Alert",
        //                $"Item '{item.Name}' is low on stock (Quantity: {item.Quantity}). Reorder now."
        //            );
        //        }
        //    }
        //}
    }
}
