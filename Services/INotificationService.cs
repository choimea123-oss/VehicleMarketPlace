using FinalWebSite.Models;

namespace FinalWebSite.Services
{
    public interface INotificationService
    {
        Task<Notification> CreateNotificationAsync(int recipientId, string recipientType, string message, string type = "Info", string? title = null, string? actionUrl = null);
        Task<IEnumerable<Notification>> GetNotificationsByRecipientAsync(int recipientId, string recipientType);
        Task<IEnumerable<Notification>> GetUnreadNotificationsByRecipientAsync(int recipientId, string recipientType);
        Task<bool> MarkAsReadAsync(int notificationId);
        Task<bool> MarkAllAsReadAsync(int recipientId, string recipientType);
        Task<int> GetUnreadCountAsync(int recipientId, string recipientType);
        Task<bool> DeleteNotificationAsync(int notificationId);
        
        // Specific notification types
        Task NotifyNewPurchaseAsync(int ownerId, string customerName, string vehicleName, decimal amount);
        Task NotifyPaymentReceivedAsync(int ownerId, string customerName, string vehicleName, decimal amount, bool isFullPayment);
        Task NotifyLowStockAsync(int ownerId, string vehicleName, int currentStock);
        Task NotifyPaymentReminderAsync(int ownerId, string customerName, string vehicleName, decimal remainingBalance);
    }
}
