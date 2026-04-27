using Microsoft.AspNet.SignalR;


namespace PTE01.SignalR
{
    public class NotificationHub : Hub
    {
        public void SendMessage(string user, string message)
        {

            var clients = Clients.All;
            clients.ReceiveNotification(user, message);
        }
    }
}
