using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public partial class MainWindow : Window
{
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "notes.json");
    private readonly List<NoteEntry> _notes = new();

    public MainWindow()
    {
        InitializeComponent();
        LoadNotes();
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        string title = TitleBox.Text?.Trim() ?? string.Empty;
        string body = ContentBox.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(title) && string.IsNullOrEmpty(body))
        {
            return;
        }

        _notes.Add(new NoteEntry(DateTime.Now, title, body));
        string json = JsonSerializer.Serialize(_notes, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);

        TitleBox.Text = string.Empty;
        ContentBox.Text = string.Empty;
        RefreshList();
    }

    private void LoadNotes()
    {
        if (!File.Exists(_filePath))
        {
            return;
        }

        string json = File.ReadAllText(_filePath);
        List<NoteEntry>? loaded = JsonSerializer.Deserialize<List<NoteEntry>>(json);
        if (loaded is not null)
        {
            _notes.Clear();
            _notes.AddRange(loaded);
            RefreshList();
        }
    }

    private void RefreshList()
    {
        NotesList.ItemsSource = _notes.Select(n => $"{n.CreatedAt:yyyy-MM-dd HH:mm} - {n.Title}").ToArray();
    }

    private sealed record NoteEntry(DateTime CreatedAt, string Title, string Body);
}
