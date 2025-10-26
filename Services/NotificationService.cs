using Microsoft.EntityFrameworkCore;
using FinalWebSite.Models;
using FinalWebSite.Repositories;
using FinalWebSite.Data;
using Microsoft.AspNetCore.SignalR;
using FinalWebSite.Hubs;

namespace FinalWebSite.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<InventoryHub> _hubContext;

        public NotificationService(IUnitOfWork unitOfWork, ApplicationDbContext context, IHubContext<InventoryHub> hubContext)
        {
            _unitOfWork = unitOfWork;
            _context = context;
            _hubContext = hubContext;
        }

        public async Task<Notification> CreateNotificationAsync(int recipientId, string recipientType, string message, string type = "Info", string? title = null, string? actionUrl = null)
        {
            var notification = new Notification
            {
                RecipientId = recipientId,
                RecipientType = recipientType,
                Message = message,
                Type = type,
                Title = title,
                ActionUrl = actionUrl,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Notifications.AddAsync(notification);
            await _unitOfWork.SaveChangesAsync();

            // Send real-time notification via SignalR
            await _hubContext.Clients.Group($"{recipientType}_{recipientId}").SendAsync("ReceiveNotification", new
            {
                id = notification.Id,
                message = notification.Message,
                type = notification.Type,
                title = notification.Title,
                actionUrl = notification.ActionUrl,
                timestamp = notification.CreatedAt
            });

            return notification;
        }

        public async Task<IEnumerable<Notification>> GetNotificationsByRecipientAsync(int recipientId, string recipientType)
        {
            return await _context.Notifications
                .Where(n => n.RecipientId == recipientId && n.RecipientType == recipientType)
                .OrderByDescending(n => n.CreatedAt)
                .Take(50) // Limit to recent 50 notifications
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetUnreadNotificationsByRecipientAsync(int recipientId, string recipientType)
        {
            return await _context.Notifications
                .Where(n => n.RecipientId == recipientId && n.RecipientType == recipientType && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> MarkAsReadAsync(int notificationId)
        {
            var notification = await _context.Notifications.FindAsync(notificationId);
            if (notification == null) return false;

            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
            
            _context.Notifications.Update(notification);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarkAllAsReadAsync(int recipientId, string recipientType)
        {
            var notifications = await _context.Notifications
                .Where(n => n.RecipientId == recipientId && n.RecipientType == recipientType && !n.IsRead)
                .ToListAsync();

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
            }

            _context.Notifications.UpdateRange(notifications);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetUnreadCountAsync(int recipientId, string recipientType)
        {
            return await _context.Notifications
                .CountAsync(n => n.RecipientId == recipientId && n.RecipientType == recipientType && !n.IsRead);
        }

        public async Task<bool> DeleteNotificationAsync(int notificationId)
        {
            var notification = await _context.Notifications.FindAsync(notificationId);
            if (notification == null) return false;

            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();
            return true;
        }

        // Specific notification methods
        public async Task NotifyNewPurchaseAsync(int ownerId, string customerName, string vehicleName, decimal amount)
        {
            var message = $"New purchase: {customerName} bought {vehicleName} for ₱{amount:N2}";
            await CreateNotificationAsync(ownerId, "Owner", message, "Success", "New Purchase", "/Owner/TransactionHistory");
        }

        public async Task NotifyPaymentReceivedAsync(int ownerId, string customerName, string vehicleName, decimal amount, bool isFullPayment)
        {
            var paymentType = isFullPayment ? "Full payment" : "Partial payment";
            var message = $"{paymentType} received: {customerName} paid ₱{amount:N2} for {vehicleName}";
            await CreateNotificationAsync(ownerId, "Owner", message, "Success", "Payment Received", "/Owner/Receipts");
        }

        public async Task NotifyLowStockAsync(int ownerId, string vehicleName, int currentStock)
        {
            var message = $"Low stock alert: {vehicleName} has only {currentStock} unit(s) remaining";
            await CreateNotificationAsync(ownerId, "Owner", message, "Warning", "Low Stock Alert", "/Owner/ManageUnits");
        }

        public async Task NotifyPaymentReminderAsync(int ownerId, string customerName, string vehicleName, decimal remainingBalance)
        {
            var message = $"Payment reminder: {customerName} has ₱{remainingBalance:N2} remaining balance for {vehicleName}";
            await CreateNotificationAsync(ownerId, "Owner", message, "Info", "Payment Reminder", "/Owner/TransactionHistory");
        }
    }
}
