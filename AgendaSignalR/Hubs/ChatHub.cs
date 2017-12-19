//https://weblogs.asp.net/ricardoperes/signalr-in-asp-net-core

using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace AgendaSignalR.Hubs
{
    public class ChatHub : Hub
    {
        public async Task Send(string message)
        {
            await this.Clients.All.InvokeAsync("Send", message);
            //await this.Clients.Group("groupName").InvokeAsync("Send", message);
            //await this.Clients.Client("id").InvokeAsync("Send", message);
        }

        public override Task OnConnectedAsync()
        {
            this.Groups.AddAsync(this.Context.ConnectionId, "groupName");

            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            return base.OnDisconnectedAsync(exception);
        }

    }
}
