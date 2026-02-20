using SignalR;

var builder = Host.CreateDefaultBuilder(args);

builder.ConfigureWebHostDefaults(webBuilder =>
{
    webBuilder.UseUrls("http://0.0.0.0:5050");

    webBuilder.ConfigureServices(services =>
    {
        services.AddSignalR(options =>
            {
                options.MaximumReceiveMessageSize = 50 * 1024 * 1024;
                options.EnableDetailedErrors = true;
            })
            .AddMessagePackProtocol();
    });

    webBuilder.Configure(app =>
    {
        app.UseRouting();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapHub<MyHub>("/hub");
        });
    });
});

var host = builder.Build();

Console.WriteLine("SignalR server running on http://0.0.0.0:5050/hub");

await host.RunAsync();