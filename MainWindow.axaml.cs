using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public partial class MainWindow : Window
{
    private readonly string _filePath = ResolveNotesPath();
    private readonly List<string> _headers = new();

    public MainWindow()
    {
        InitializeComponent();
        LoadNotes();
    }

    private static string ResolveNotesPath()
    {
        DirectoryInfo? dir = new(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "notatnik.csproj")))
            {
                return Path.Combine(dir.FullName, "notatki.md");
            }
            dir = dir.Parent;
        }

        return Path.Combine(Environment.CurrentDirectory, "notatki.md");
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        string title = (TitleBox.Text ?? string.Empty).Replace("\r", " ").Replace("\n", " ").Trim();
        string body = (ContentBox.Text ?? string.Empty).Replace("\r\n", "\n").TrimEnd();
        if (string.IsNullOrEmpty(title) && string.IsNullOrEmpty(body))
        {
            return;
        }

        if (string.IsNullOrEmpty(title))
        {
            title = "Bez tytułu";
        }

        string header = $"## {DateTime.Now:yyyy-MM-dd HH:mm} — {title}";
        string entry = string.IsNullOrEmpty(body) ? header : $"{header}\n{body}";

        try
        {
            string existing = File.Exists(_filePath)
                ? File.ReadAllText(_filePath, Encoding.UTF8).Replace("\r\n", "\n").Trim()
                : string.Empty;

            string updated = string.IsNullOrEmpty(existing)
                ? entry + "\n"
                : entry + "\n\n" + existing + "\n";

            File.WriteAllText(_filePath, updated, new UTF8Encoding(false));
            StatusText.Text = "Zapisano";
            TitleBox.Text = string.Empty;
            ContentBox.Text = string.Empty;
            LoadNotes();
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Nie udało się zapisać: {ex.Message}";
        }
    }

    private void LoadNotes()
    {
        _headers.Clear();
        if (File.Exists(_filePath))
        {
            foreach (string line in File.ReadAllLines(_filePath, Encoding.UTF8))
            {
                if (line.StartsWith("## ", StringComparison.Ordinal))
                {
                    _headers.Add(line.Substring(3));
                }
            }
        }

        NotesList.ItemsSource = _headers.ToArray();
    }
}
