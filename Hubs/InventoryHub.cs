using Microsoft.AspNetCore.SignalR;
using FinalWebSite.Models;

namespace FinalWebSite.Hubs
{
    public class InventoryHub : Hub
    {
        /// <summary>
        /// Notify all clients about stock level changes
        /// </summary>
        public async Task NotifyStockChange(int unitId, string vehicleName, int newStock, string stockLevel)
        {
            await Clients.All.SendAsync("ReceiveStockUpdate", new
            {
                unitId,
                vehicleName,
                newStock,
                stockLevel,
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Notify all clients about a new vehicle added
        /// </summary>
        public async Task NotifyNewUnit(int unitId, string vehicleName, string companyName, decimal price)
        {
            await Clients.All.SendAsync("ReceiveNewUnit", new
            {
                unitId,
                vehicleName,
                companyName,
                price,
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Notify owner about payment received
        /// </summary>
        public async Task NotifyPaymentReceived(int ownerId, decimal amount, string vehicleName, bool isFullPayment)
        {
            await Clients.Group($"Owner_{ownerId}").SendAsync("ReceivePaymentNotification", new
            {
                amount,
                vehicleName,
                isFullPayment,
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Notify all relevant parties about a completed sale
        /// </summary>
        public async Task NotifySaleCompleted(int unitId, string vehicleName, int ownerId, decimal totalAmount)
        {
            // Notify the owner
            await Clients.Group($"Owner_{ownerId}").SendAsync("ReceiveSaleNotification", new
            {
                unitId,
                vehicleName,
                totalAmount,
                timestamp = DateTime.UtcNow
            });

            // Notify all clients about stock change
            await Clients.All.SendAsync("ReceiveStockUpdate", new
            {
                unitId,
                vehicleName,
                message = "Vehicle sold",
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Notify admin about pending owner verification
        /// </summary>
        public async Task NotifyAdminNewOwner(string ownerName, string companyName)
        {
            await Clients.Group("Admins").SendAsync("ReceiveNewOwnerNotification", new
            {
                ownerName,
                companyName,
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Notify owner about verification status
        /// </summary>
        public async Task NotifyOwnerVerification(int ownerId, bool isApproved, string message)
        {
            await Clients.Group($"Owner_{ownerId}").SendAsync("ReceiveVerificationNotification", new
            {
                isApproved,
                message,
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Notify about commission payment
        /// </summary>
        public async Task NotifyCommissionPaid(int ownerId, decimal commissionAmount)
        {
            await Clients.Group($"Owner_{ownerId}").SendAsync("ReceiveCommissionNotification", new
            {
                commissionAmount,
                message = "Commission payment confirmed",
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Join user-specific group for targeted notifications
        /// </summary>
        public async Task JoinUserGroup(string userType, int userId)
        {
            string groupName = $"{userType}_{userId}";
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

            if (userType == "Admin")
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");
            }
        }

        /// <summary>
        /// Leave user-specific group
        /// </summary>
        public async Task LeaveUserGroup(string userType, int userId)
        {
            string groupName = $"{userType}_{userId}";
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);

            if (userType == "Admin")
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, "Admins");
            }
        }

        /// <summary>
        /// Handle client connection
        /// </summary>
        public override async Task OnConnectedAsync()
        {
            await Clients.Caller.SendAsync("Connected", new
            {
                connectionId = Context.ConnectionId,
                timestamp = DateTime.UtcNow
            });

            await base.OnConnectedAsync();
        }

        /// <summary>
        /// Handle client disconnection
        /// </summary>
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
}
