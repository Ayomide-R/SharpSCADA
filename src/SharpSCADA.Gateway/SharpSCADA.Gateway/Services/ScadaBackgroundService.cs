using Microsoft.AspNetCore.SignalR;
using SharpSCADA.Gateway.Hubs;

namespace SharpSCADA.Gateway.Services;

public class ScadaBackgroundService : BackgroundService
{
    private readonly IHubContext<ScadaHub> _hubContext;
    private readonly ILogger<ScadaBackgroundService> _logger;

    public ScadaBackgroundService(IHubContext<ScadaHub> hubContext, ILogger<ScadaBackgroundService> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("SCADA Background Service is starting.");

        var random = new Random();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Simulate some tag data
                var data = new
                {
                    Tag = "Simulated.RandomValue",
                    Value = random.Next(0, 100),
                    Timestamp = DateTime.UtcNow
                };

                // Broadcast to all clients
                await _hubContext.Clients.All.SendAsync("TagUpdated", data.Tag, data, stoppingToken);
                
                // Log occasionally
                // _logger.LogInformation($"Broadcasted: {data.Tag} = {data.Value}");

                await Task.Delay(1000, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SCADA loop");
                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}
