using System;
using System.Collections.Generic;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public partial class MainWindow : Window
{
    private readonly string _filePath = Path.Combine(Environment.CurrentDirectory, "notes.txt");
    private readonly List<string> _titles = new();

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

        string block = $"=== {title} ==={Environment.NewLine}{body}{Environment.NewLine}---{Environment.NewLine}";
        File.AppendAllText(_filePath, block);
        _titles.Add(title);

        TitleBox.Text = string.Empty;
        ContentBox.Text = string.Empty;
        NotesList.ItemsSource = _titles.ToArray();
    }

    private void LoadNotes()
    {
        if (!File.Exists(_filePath))
        {
            return;
        }

        foreach (string line in File.ReadAllLines(_filePath))
        {
            if (line.StartsWith("=== ") && line.EndsWith(" ==="))
            {
                _titles.Add(line.Substring(4, line.Length - 8));
            }
        }

        NotesList.ItemsSource = _titles.ToArray();
    }
}
