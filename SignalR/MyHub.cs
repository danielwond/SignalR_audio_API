namespace SignalR;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

public class MyHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        Console.WriteLine($"Client connected: {Context.ConnectionId}");
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        Console.WriteLine($"Client disconnected: {Context.ConnectionId}");

        if (exception != null)
            Console.WriteLine($"Disconnect error: {exception}");

        await base.OnDisconnectedAsync(exception);
    }

    public async Task SendAudio(List<int> audioBytes)
    {
        // convert int[] → byte[]
        var bytes = audioBytes.Select(x => (byte)x).ToArray();

        Console.WriteLine($"Received audio: {bytes.Length}");

        var path = $"received_{DateTime.Now.Ticks}.wav";

        await File.WriteAllBytesAsync(path, bytes);

        Console.WriteLine($"Saved: {path}");
    }    
    public async Task SendMessage(string message)
    {
        Console.WriteLine($"Message: {message}");
        await Clients.All.SendAsync("ReceiveMessage", message);
    }
}