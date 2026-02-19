using Microsoft.AspNetCore.SignalR;

namespace SharpSCADA.Gateway.Hubs;

public class ScadaHub : Hub
{
    public async Task SendCommand(string tag, object value)
    {
        // Placeholder for command handling
        await Clients.All.SendAsync("TagUpdated", tag, value);
    }
}
