using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public partial class MainWindow : Window
{
    private readonly string _filePath = Path.Combine(Environment.CurrentDirectory, "notatki.md");
    private readonly List<string> _headers = new();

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

        string header = $"## {DateTime.Now:yyyy-MM-dd HH:mm:ss} — {title}";
        string entry = $"{header}{Environment.NewLine}{body}";
        string existing = File.Exists(_filePath) ? File.ReadAllText(_filePath, Encoding.UTF8).Trim() : string.Empty;
        string updated = string.IsNullOrEmpty(existing)
            ? entry + Environment.NewLine
            : entry + Environment.NewLine + Environment.NewLine + existing + Environment.NewLine;

        File.WriteAllText(_filePath, updated, new UTF8Encoding(false));

        TitleBox.Text = string.Empty;
        ContentBox.Text = string.Empty;
        LoadNotes();
    }

    private void LoadNotes()
    {
        _headers.Clear();
        if (File.Exists(_filePath))
        {
            foreach (string line in File.ReadAllLines(_filePath, Encoding.UTF8))
            {
                if (line.StartsWith("## "))
                {
                    _headers.Add(line.Substring(3));
                }
            }
        }

        NotesList.ItemsSource = _headers.ToArray();
    }
}
