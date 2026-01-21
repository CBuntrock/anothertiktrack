using System.Text.Json;
using TikTokCommentsExporter.Models;

namespace TikTokCommentsExporter.Services;

public enum ExportFormat
{
    Json,
    Csv
}

public class CommentExporter : IDisposable
{
    private readonly string _filePath;
    private readonly ExportFormat _format;
    private readonly List<Comment> _comments = new();
    private readonly object _lock = new();
    private readonly StreamWriter? _csvWriter;
    private bool _disposed;

    public CommentExporter(string filePath, ExportFormat format)
    {
        _filePath = filePath;
        _format = format;

        if (_format == ExportFormat.Csv)
        {
            _csvWriter = new StreamWriter(_filePath, append: false);
            _csvWriter.WriteLine(Comment.CsvHeader);
            _csvWriter.Flush();
        }
    }

    public void AddComment(Comment comment)
    {
        lock (_lock)
        {
            _comments.Add(comment);

            if (_format == ExportFormat.Csv && _csvWriter != null)
            {
                _csvWriter.WriteLine(comment.ToCsvLine());
                _csvWriter.Flush();
            }
        }
    }

    public void Save()
    {
        lock (_lock)
        {
            if (_format == ExportFormat.Json)
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };
                var json = JsonSerializer.Serialize(_comments, options);
                File.WriteAllText(_filePath, json);
            }
        }
    }

    public int CommentCount
    {
        get
        {
            lock (_lock)
            {
                return _comments.Count;
            }
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        Save();
        _csvWriter?.Dispose();
    }
}
