using Microsoft.AspNetCore.Mvc;
using FinalWebSite.Services;
using FinalWebSite.Models;

namespace FinalWebSite.Controllers
{
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        // GET: /Notification/GetNotifications
        [HttpGet]
        public async Task<IActionResult> GetNotifications()
        {
            var userType = HttpContext.Session.GetString("UserType");
            var userIdStr = HttpContext.Session.GetString("UserId");
            
            if (string.IsNullOrEmpty(userType) || string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return Json(new { success = false, message = "User not authenticated" });
            }

            var notifications = await _notificationService.GetNotificationsByRecipientAsync(userId, userType);
            var unreadCount = await _notificationService.GetUnreadCountAsync(userId, userType);

            return Json(new { 
                success = true, 
                notifications = notifications.Select(n => new {
                    id = n.Id,
                    message = n.Message,
                    type = n.Type,
                    title = n.Title,
                    actionUrl = n.ActionUrl,
                    isRead = n.IsRead,
                    createdAt = n.CreatedAt.ToString("MMM dd, yyyy HH:mm")
                }),
                unreadCount = unreadCount
            });
        }

        // POST: /Notification/MarkAsRead/{id}
        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var result = await _notificationService.MarkAsReadAsync(id);
            return Json(new { success = result });
        }

        // POST: /Notification/MarkAllAsRead
        [HttpPost]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var userType = HttpContext.Session.GetString("UserType");
            var userIdStr = HttpContext.Session.GetString("UserId");
            
            if (string.IsNullOrEmpty(userType) || string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return Json(new { success = false, message = "User not authenticated" });
            }

            var result = await _notificationService.MarkAllAsReadAsync(userId, userType);
            return Json(new { success = result });
        }

        // GET: /Notification/GetUnreadCount
        [HttpGet]
        public async Task<IActionResult> GetUnreadCount()
        {
            var userType = HttpContext.Session.GetString("UserType");
            var userIdStr = HttpContext.Session.GetString("UserId");
            
            if (string.IsNullOrEmpty(userType) || string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return Json(new { success = false, count = 0 });
            }

            var count = await _notificationService.GetUnreadCountAsync(userId, userType);
            return Json(new { success = true, count = count });
        }

        // DELETE: /Notification/Delete/{id}
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _notificationService.DeleteNotificationAsync(id);
            return Json(new { success = result });
        }
    }
}
