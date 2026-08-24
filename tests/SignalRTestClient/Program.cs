using Microsoft.AspNetCore.SignalR.Client;
using SupportTicket.Application.Abstractions.Notifications.Contracts;
Console.WriteLine("SignalR Test Client");
Console.WriteLine("===================");

const string hubUrl = "http://localhost:5025/hubs/tickets";

var accessToken = Environment.GetEnvironmentVariable(
    "SUPPORT_TICKET_ACCESS_TOKEN");

if (string.IsNullOrWhiteSpace(accessToken))
{
    Console.WriteLine(
        "ERROR: SUPPORT_TICKET_ACCESS_TOKEN environment variable is missing.");

    return;
}

var connection = new HubConnectionBuilder()
    .WithUrl(
        hubUrl,
        options =>
        {
            options.AccessTokenProvider = () =>
                Task.FromResult<string?>(accessToken);
        })
    .WithAutomaticReconnect()
    .Build();

connection.On<TicketCommentNotification>(
    "CommentAdded",
    notification =>
    {
        Console.WriteLine();
        Console.WriteLine("======================================");
        Console.WriteLine("REAL-TIME COMMENT RECEIVED");
        Console.WriteLine("======================================");
        Console.WriteLine($"Comment ID : {notification.CommentId}");
        Console.WriteLine($"Ticket ID  : {notification.TicketId}");
        Console.WriteLine($"Author ID  : {notification.AuthorId}");
        Console.WriteLine($"Content    : {notification.Content}");
        Console.WriteLine($"Created UTC: {notification.CreatedAtUtc:O}");
        Console.WriteLine("======================================");
        Console.WriteLine();
    });

connection.Reconnecting += error =>
{
    Console.WriteLine(
        $"Connection lost. Reconnecting... {error?.Message}");

    return Task.CompletedTask;
};

connection.Reconnected += connectionId =>
{
    Console.WriteLine(
        $"Reconnected. Connection ID: {connectionId}");

    return Task.CompletedTask;
};

connection.Closed += error =>
{
    Console.WriteLine(
        $"Connection closed: {error?.Message}");

    return Task.CompletedTask;
};

try
{
    Console.WriteLine();
    Console.WriteLine("Connecting to SignalR...");

    await connection.StartAsync();

    Console.WriteLine("SUCCESS: Connected to SignalR.");
    Console.WriteLine($"State: {connection.State}");

    if (args.Length == 0 ||
        !Guid.TryParse(args[0], out var ticketId))
    {
        Console.WriteLine(
            "ERROR: Please provide a valid ticket ID.");

        Console.WriteLine();
        Console.WriteLine("Usage:");
        Console.WriteLine(
            "dotnet run --project tests\\SignalRTestClient -- <ticket-id>");

        return;
    }

    Console.WriteLine();
    Console.WriteLine($"Ticket ID: {ticketId}");

    await connection.InvokeAsync(
        "JoinTicketGroup",
        ticketId);

    Console.WriteLine(
        "SUCCESS: Joined ticket group.");

    Console.WriteLine();
    Console.WriteLine("Waiting for CommentAdded events...");
    Console.WriteLine("Press ENTER to disconnect.");

    Console.ReadLine();

    await connection.InvokeAsync(
        "LeaveTicketGroup",
        ticketId);

    await connection.StopAsync();

    Console.WriteLine("Disconnected.");
}