using TikTokLiveSharp.Client;
using TikTokLiveSharp.Events;
using TikTokCommentsExporter.Models;
using TikTokCommentsExporter.Services;

namespace TikTokCommentsExporter;

class Program
{
    private static CommentExporter? _exporter;
    private static TikTokLiveClient? _client;

    static async Task Main(string[] args)
    {
        Console.WriteLine("=== TikTok Live Comments Exporter ===\n");

        // Parse arguments
        string? roomId = null;
        string? hostId = null;
        ExportFormat format = ExportFormat.Json;
        string? outputPath = null;

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i].ToLower())
            {
                case "--roomid" or "-r":
                    if (i + 1 < args.Length) roomId = args[++i];
                    break;
                case "--host" or "-h":
                    if (i + 1 < args.Length) hostId = args[++i];
                    break;
                case "--format" or "-f":
                    if (i + 1 < args.Length)
                    {
                        var formatStr = args[++i].ToLower();
                        format = formatStr == "csv" ? ExportFormat.Csv : ExportFormat.Json;
                    }
                    break;
                case "--output" or "-o":
                    if (i + 1 < args.Length) outputPath = args[++i];
                    break;
                case "--help":
                    PrintHelp();
                    return;
            }
        }

        // Interactive mode if no arguments provided
        if (string.IsNullOrEmpty(roomId) && string.IsNullOrEmpty(hostId))
        {
            Console.Write("Enter TikTok username (Host-ID) or Room-ID: ");
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Error: No input provided.");
                return;
            }

            // If it looks like a room ID (numeric), use it as room ID, otherwise as host ID
            if (long.TryParse(input, out _))
            {
                roomId = input;
            }
            else
            {
                hostId = input;
            }
        }

        // Ask for format if not specified
        if (outputPath == null)
        {
            Console.Write("Export format (json/csv) [json]: ");
            var formatInput = Console.ReadLine()?.Trim().ToLower();
            if (formatInput == "csv")
            {
                format = ExportFormat.Csv;
            }
        }

        // Generate output filename
        var identifier = hostId ?? roomId ?? "unknown";
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var extension = format == ExportFormat.Csv ? "csv" : "json";
        outputPath ??= $"comments_{identifier}_{timestamp}.{extension}";

        Console.WriteLine($"\nOutput file: {outputPath}");
        Console.WriteLine($"Format: {format}");
        Console.WriteLine();

        // Initialize exporter
        _exporter = new CommentExporter(outputPath, format);

        // Setup cancellation
        var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            Console.WriteLine("\n\nStopping... Saving comments...");
            cts.Cancel();
        };

        try
        {
            // Create TikTok client
            Console.WriteLine("Connecting to TikTok Live...");

            _client = new TikTokLiveClient(hostId ?? string.Empty, roomId);

            // Subscribe to events
            _client.OnConnected += OnConnected;
            _client.OnDisconnected += OnDisconnected;
            _client.OnChatMessage += OnChatMessage;
            _client.OnJoin += OnJoin;
            _client.OnLiveEnded += OnLiveEnded;

            // Connect
            var connectedRoomId = await _client.Connect();
            Console.WriteLine($"Connected to room: {connectedRoomId}");
            Console.WriteLine("Listening for comments... Press Ctrl+C to stop.\n");

            // Keep running until cancelled
            try
            {
                await Task.Delay(Timeout.Infinite, cts.Token);
            }
            catch (TaskCanceledException)
            {
                // Expected when cancelled
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }
        finally
        {
            _client?.Disconnect();
            _exporter?.Dispose();

            Console.WriteLine($"\nTotal comments saved: {_exporter?.CommentCount ?? 0}");
            Console.WriteLine($"Output saved to: {outputPath}");
        }
    }

    private static void OnConnected(TikTokLiveClient client, bool connected)
    {
        if (connected)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("[Connected] Successfully connected to TikTok Live!");
            Console.ResetColor();
        }
    }

    private static void OnDisconnected(TikTokLiveClient client, bool byHost)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[Disconnected] {(byHost ? "Stream ended by host" : "Connection lost")}");
        Console.ResetColor();
    }

    private static void OnChatMessage(TikTokLiveClient client, Chat chat)
    {
        var comment = new Comment
        {
            Timestamp = DateTime.Now,
            UserId = chat.Sender?.UniqueId ?? string.Empty,
            Username = chat.Sender?.UniqueId ?? string.Empty,
            Nickname = chat.Sender?.Nickname ?? string.Empty,
            Message = chat.Message ?? string.Empty,
            IsSubscriber = chat.Sender?.IsSubscriber ?? false,
            IsModerator = chat.Sender?.IsModerator ?? false
        };

        _exporter?.AddComment(comment);

        // Display in console
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write($"[{comment.Timestamp:HH:mm:ss}] ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($"{comment.Nickname}");
        if (!string.IsNullOrEmpty(comment.Username) && comment.Username != comment.Nickname)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($" (@{comment.Username})");
        }
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine($": {comment.Message}");
        Console.ResetColor();
    }

    private static void OnJoin(TikTokLiveClient client, User user)
    {
        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine($"[Join] {user.Nickname} joined the stream");
        Console.ResetColor();
    }

    private static void OnLiveEnded(TikTokLiveClient client, EventArgs e)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\n[Stream Ended] The live stream has ended.");
        Console.ResetColor();
    }

    private static void PrintHelp()
    {
        Console.WriteLine(@"TikTok Live Comments Exporter

Usage: TikTokCommentsExporter [options]

Options:
  --host, -h <username>    TikTok username of the host
  --roomid, -r <id>        Room ID of the live stream
  --format, -f <format>    Export format: json or csv (default: json)
  --output, -o <path>      Output file path (auto-generated if not specified)
  --help                   Show this help message

Examples:
  TikTokCommentsExporter --host username
  TikTokCommentsExporter --roomid 7123456789 --format csv
  TikTokCommentsExporter -h username -f json -o mycomments.json

If no arguments are provided, the application will run in interactive mode.");
    }
}
