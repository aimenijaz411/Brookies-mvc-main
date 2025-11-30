using Microsoft.AspNetCore.SignalR;

namespace Brookies.Hubs
{
    public class NotificationHub : Hub
    {
        //Server methods
        public async Task SendNotification(string message)
        {
            await Clients.All.SendAsync("ReceiveNotification", message);
        }
    }
}
