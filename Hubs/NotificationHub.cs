using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace FinalWebSite.Hubs
{
    public class NotificationHub : Hub
    {
        public async Task SendNotification(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveNotification", user, message);
        }

        public override async Task OnConnectedAsync()
        {
            var http = Context.GetHttpContext();
            var userType = http?.Session.GetString("UserType");
            var userId = http?.Session.GetString("UserId");

            if (!string.IsNullOrEmpty(userType))
            {
                if (userType == "Admin")
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");
                }
                else if (userType == "Owner" && !string.IsNullOrEmpty(userId))
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, $"Owner_{userId}");
                }
                else if (userType == "Customer" && !string.IsNullOrEmpty(userId))
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, $"Customer_{userId}");
                }
            }

            await base.OnConnectedAsync();
        }
    }
}
