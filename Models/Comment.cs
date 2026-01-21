namespace TikTokCommentsExporter.Models;

public class Comment
{
    public DateTime Timestamp { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsSubscriber { get; set; }
    public bool IsModerator { get; set; }

    public string ToCsvLine()
    {
        // Escape quotes and commas in fields
        static string EscapeCsv(string value) =>
            value.Contains(',') || value.Contains('"') || value.Contains('\n')
                ? $"\"{value.Replace("\"", "\"\"")}\""
                : value;

        return $"{Timestamp:yyyy-MM-dd HH:mm:ss},{EscapeCsv(UserId)},{EscapeCsv(Username)},{EscapeCsv(Nickname)},{EscapeCsv(Message)},{IsSubscriber},{IsModerator}";
    }

    public static string CsvHeader => "Timestamp,UserId,Username,Nickname,Message,IsSubscriber,IsModerator";
}
