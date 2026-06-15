using Microsoft.Win32;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace MarkdownViewer.Wpf;

public partial class MainWindow : Window
{
    private static readonly Geometry ArrowLeftIcon = Geometry.Parse("M 16 8 L 10 14 L 16 20");
    private static readonly Geometry ArrowRightIcon = Geometry.Parse("M 10 8 L 16 14 L 10 20");
    private static readonly Brush Ink = BrushFrom("#17202A");
    private static readonly Brush Body = BrushFrom("#334155");
    private static readonly Brush Muted = BrushFrom("#607085");
    private static readonly Brush Line = BrushFrom("#D8E4EC");
    private static readonly Brush CodeBackground = BrushFrom("#F6F8FA");
    private static readonly Brush DarkCodeBackground = BrushFrom("#102033");
    private static readonly Brush DarkCodeText = BrushFrom("#E6EDF3");
    private static readonly Regex WordRegex = new(@"[\p{L}\p{N}_-]+", RegexOptions.Compiled);
    private readonly GridLength _fileInfoExpandedWidth = new(300);
    private bool _isFileInfoVisible = true;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void OpenButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Chon file Markdown",
            Filter = "Markdown hoac text (*.md;*.markdown;*.txt)|*.md;*.markdown;*.txt|Tat ca file (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) == true)
        {
            OpenMarkdownFile(dialog.FileName);
        }
    }

    private void PasteButton_Click(object sender, RoutedEventArgs e)
    {
        PasteMarkdownFromClipboard();
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        Document.Blocks.Clear();
        Viewer.Visibility = Visibility.Collapsed;
        EmptyState.Visibility = Visibility.Visible;
        FileNameText.Text = "Chua co noi dung";
        FileMetaText.Text = "Keo file Markdown vao vung ben phai hoac dan text.";
        LineCountText.Text = "0";
        WordCountText.Text = "0";
        Title = "Markdown Viewer";
    }

    private void ToggleFileInfoButton_Click(object sender, RoutedEventArgs e)
    {
        _isFileInfoVisible = !_isFileInfoVisible;
        FileInfoPanel.Visibility = _isFileInfoVisible ? Visibility.Visible : Visibility.Collapsed;
        FileInfoColumn.Width = _isFileInfoVisible ? _fileInfoExpandedWidth : new GridLength(0);
        ToggleFileInfoIcon.Data = _isFileInfoVisible ? ArrowLeftIcon : ArrowRightIcon;

        if (sender is FrameworkElement button)
        {
            button.ToolTip = _isFileInfoVisible ? "An thong tin file" : "Hien thong tin file";
        }
    }

    private void Window_DragOver(object sender, DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    private void Window_Drop(object sender, DragEventArgs e)
    {
        if (e.Data.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
        {
            OpenMarkdownFile(files[0]);
        }
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.V)
        {
            e.Handled = PasteMarkdownFromClipboard(showEmptyClipboardMessage: false);
        }
    }

    public void OpenMarkdownFile(string path)
    {
        if (!File.Exists(path)) return;

        var extension = Path.GetExtension(path).ToLowerInvariant();
        if (extension is not (".md" or ".markdown" or ".txt"))
        {
            MessageBox.Show(this, "Vui long chon file Markdown hoac text.", "Khong ho tro file", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        try
        {
            var text = File.ReadAllText(path);
            var info = new FileInfo(path);
            ShowMarkdownContent(
                text,
                info.Name,
                $"{info.Length / 1024.0:F1} KB - Cap nhat: {info.LastWriteTime:dd/MM/yyyy HH:mm}",
                info.Name);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Khong the mo file.\n\n{ex.Message}", "Loi doc file", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private bool PasteMarkdownFromClipboard(bool showEmptyClipboardMessage = true)
    {
        try
        {
            if (!Clipboard.ContainsText())
            {
                if (showEmptyClipboardMessage)
                {
                    MessageBox.Show(this, "Clipboard khong co text Markdown de dan.", "Khong co noi dung", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                return false;
            }

            var text = Clipboard.GetText();
            if (string.IsNullOrWhiteSpace(text))
            {
                if (showEmptyClipboardMessage)
                {
                    MessageBox.Show(this, "Clipboard dang trong hoac chi co khoang trang.", "Khong co noi dung", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                return false;
            }

            ShowMarkdownContent(
                text,
                "Noi dung vua dan",
                $"{text.Length:N0} ky tu - Dan luc: {DateTime.Now:dd/MM/yyyy HH:mm}",
                "Clipboard");
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Khong the doc text tu clipboard.\n\n{ex.Message}", "Loi clipboard", MessageBoxButton.OK, MessageBoxImage.Error);
            return true;
        }
    }

    private void ShowMarkdownContent(string markdown, string sourceName, string metaText, string titleSuffix)
    {
        RenderMarkdown(markdown);
        FileNameText.Text = sourceName;
        FileMetaText.Text = metaText;
        LineCountText.Text = CountLines(markdown).ToString("N0");
        WordCountText.Text = WordRegex.Matches(markdown).Count.ToString("N0");
        Title = $"Markdown Viewer - {titleSuffix}";
        EmptyState.Visibility = Visibility.Collapsed;
        Viewer.Visibility = Visibility.Visible;
    }

    private void RenderMarkdown(string markdown)
    {
        Document.Blocks.Clear();
        Document.FontFamily = new FontFamily("Be Vietnam Pro, Segoe UI, Arial");
        Document.FontSize = 15;
        Document.Foreground = Body;

        var lines = markdown.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        for (var i = 0; i < lines.Length; i++)
        {
            var trimmed = lines[i].Trim();
            if (string.IsNullOrWhiteSpace(trimmed)) continue;

            if (trimmed.StartsWith("```", StringComparison.Ordinal))
            {
                var codeLines = new List<string>();
                i++;
                while (i < lines.Length && !lines[i].Trim().StartsWith("```", StringComparison.Ordinal))
                {
                    codeLines.Add(lines[i]);
                    i++;
                }
                AddCodeBlock(string.Join(Environment.NewLine, codeLines));
                continue;
            }

            if (TryAddTable(lines, ref i)) continue;

            var heading = Regex.Match(trimmed, @"^(#{1,6})\s+(.+)$");
            if (heading.Success)
            {
                AddHeading(heading.Groups[2].Value, Math.Min(heading.Groups[1].Value.Length, 4));
                continue;
            }

            if (Regex.IsMatch(trimmed, @"^[-*_]{3,}$"))
            {
                Document.Blocks.Add(new BlockUIContainer(new System.Windows.Controls.Separator { Background = Line, Margin = new Thickness(0, 10, 0, 10) }));
                continue;
            }

            if (trimmed.StartsWith(">", StringComparison.Ordinal))
            {
                var quote = new List<string>();
                while (i < lines.Length && lines[i].TrimStart().StartsWith(">", StringComparison.Ordinal))
                {
                    quote.Add(Regex.Replace(lines[i].Trim(), @"^>\s?", string.Empty));
                    i++;
                }
                i--;
                AddQuote(string.Join(Environment.NewLine, quote));
                continue;
            }

            if (Regex.IsMatch(trimmed, @"^([-*+]\s+|\d+\.\s+)"))
            {
                var ordered = Regex.IsMatch(trimmed, @"^\d+\.\s+");
                var list = new List { MarkerStyle = ordered ? TextMarkerStyle.Decimal : TextMarkerStyle.Disc, Margin = new Thickness(22, 8, 0, 10), Foreground = Body };
                var pattern = ordered ? @"^\d+\.\s+" : @"^[-*+]\s+";
                while (i < lines.Length && Regex.IsMatch(lines[i].Trim(), pattern))
                {
                    var paragraph = new Paragraph { Margin = new Thickness(0, 2, 0, 2) };
                    AddInline(paragraph.Inlines, Regex.Replace(lines[i].Trim(), pattern, string.Empty));
                    list.ListItems.Add(new ListItem(paragraph));
                    i++;
                }
                i--;
                Document.Blocks.Add(list);
                continue;
            }

            var paragraphLines = new List<string> { trimmed };
            while (i + 1 < lines.Length && !string.IsNullOrWhiteSpace(lines[i + 1]))
            {
                var next = lines[i + 1].Trim();
                if (Regex.IsMatch(next, @"^(#{1,6})\s+") ||
                    next.StartsWith("```", StringComparison.Ordinal) ||
                    next.StartsWith(">", StringComparison.Ordinal) ||
                    Regex.IsMatch(next, @"^([-*+]\s+|\d+\.\s+)"))
                {
                    break;
                }
                paragraphLines.Add(next);
                i++;
            }
            AddParagraph(string.Join(" ", paragraphLines));
        }
    }

    private bool TryAddTable(string[] lines, ref int index)
    {
        if (index + 1 >= lines.Length) return false;
        var header = lines[index].Trim();
        var divider = lines[index + 1].Trim();
        if (!header.Contains('|') || !Regex.IsMatch(divider, @"^\|?\s*:?-{3,}:?\s*(\|\s*:?-{3,}:?\s*)+\|?$")) return false;

        var table = new Table { CellSpacing = 0, Margin = new Thickness(0, 8, 0, 14) };
        var columns = SplitTableRow(header).Count;
        for (var c = 0; c < columns; c++) table.Columns.Add(new TableColumn());

        var rowGroup = new TableRowGroup();
        table.RowGroups.Add(rowGroup);
        AddTableRow(rowGroup, SplitTableRow(header), true);
        index += 2;
        while (index < lines.Length && lines[index].Contains('|') && !string.IsNullOrWhiteSpace(lines[index]))
        {
            AddTableRow(rowGroup, SplitTableRow(lines[index]), false);
            index++;
        }
        index--;
        Document.Blocks.Add(table);
        return true;
    }

    private static List<string> SplitTableRow(string row) => row.Trim().Trim('|').Split('|').Select(cell => cell.Trim()).ToList();

    private static void AddTableRow(TableRowGroup group, List<string> cells, bool isHeader)
    {
        var row = new TableRow();
        foreach (var cellText in cells)
        {
            var paragraph = new Paragraph { Margin = new Thickness(0) };
            AddInline(paragraph.Inlines, cellText);
            var cell = new TableCell(paragraph)
            {
                Padding = new Thickness(9, 7, 9, 7),
                BorderBrush = Line,
                BorderThickness = new Thickness(0, 0, 1, 1),
                Background = isHeader ? BrushFrom("#F8FAFC") : Brushes.White,
                FontWeight = isHeader ? FontWeights.Bold : FontWeights.Normal
            };
            row.Cells.Add(cell);
        }
        group.Rows.Add(row);
    }

    private void AddHeading(string text, int level)
    {
        var paragraph = new Paragraph { Foreground = Ink, FontWeight = FontWeights.Bold, Margin = new Thickness(0, level == 1 ? 0 : 14, 0, 8) };
        paragraph.FontSize = level switch { 1 => 30, 2 => 24, 3 => 20, _ => 17 };
        AddInline(paragraph.Inlines, text);
        Document.Blocks.Add(paragraph);
    }

    private void AddParagraph(string text)
    {
        var paragraph = new Paragraph { Margin = new Thickness(0, 4, 0, 10), Foreground = Body };
        AddInline(paragraph.Inlines, text);
        Document.Blocks.Add(paragraph);
    }

    private void AddQuote(string text)
    {
        var paragraph = new Paragraph { Margin = new Thickness(0), Foreground = Muted };
        AddInline(paragraph.Inlines, text);
        var box = new System.Windows.Controls.RichTextBox
        {
            Document = new FlowDocument(paragraph),
            BorderThickness = new Thickness(0),
            Background = Brushes.Transparent,
            IsReadOnly = true,
            IsDocumentEnabled = true
        };
        var border = new System.Windows.Controls.Border
        {
            Background = BrushFrom("#F5FAFF"),
            BorderBrush = BrushFrom("#1976D2"),
            BorderThickness = new Thickness(4, 0, 0, 0),
            CornerRadius = new CornerRadius(0, 6, 6, 0),
            Padding = new Thickness(12),
            Margin = new Thickness(0, 6, 0, 12),
            Child = box
        };
        Document.Blocks.Add(new BlockUIContainer(border));
    }

    private void AddCodeBlock(string code)
    {
        var paragraph = new Paragraph(new Run(code))
        {
            FontFamily = new FontFamily("Cascadia Mono, Consolas"),
            FontSize = 13,
            Foreground = DarkCodeText,
            Margin = new Thickness(0)
        };
        var box = new System.Windows.Controls.RichTextBox
        {
            Document = new FlowDocument(paragraph),
            Background = DarkCodeBackground,
            BorderThickness = new Thickness(0),
            Padding = new Thickness(12),
            IsReadOnly = true,
            HorizontalScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility.Disabled,
            FontFamily = new FontFamily("Cascadia Mono, Consolas")
        };
        var border = new System.Windows.Controls.Border { CornerRadius = new CornerRadius(8), Margin = new Thickness(0, 8, 0, 14), Child = box };
        Document.Blocks.Add(new BlockUIContainer(border));
    }

    private static void AddInline(InlineCollection inlines, string text)
    {
        var pattern = new Regex(@"(`[^`]+`|\*\*[^*]+\*\*|__[^_]+__|\[[^\]]+\]\([^)]+\))");
        var position = 0;
        foreach (Match match in pattern.Matches(text))
        {
            if (match.Index > position) inlines.Add(new Run(text[position..match.Index]));
            var token = match.Value;
            if (token.StartsWith("`", StringComparison.Ordinal))
            {
                inlines.Add(new Run(token.Trim('`')) { FontFamily = new FontFamily("Cascadia Mono, Consolas"), Background = CodeBackground });
            }
            else if (token.StartsWith("**", StringComparison.Ordinal) || token.StartsWith("__", StringComparison.Ordinal))
            {
                inlines.Add(new Bold(new Run(token[2..^2])));
            }
            else
            {
                var link = Regex.Match(token, @"^\[([^\]]+)\]\(([^)]+)\)$");
                if (link.Success)
                {
                    var hyperlink = new Hyperlink(new Run(link.Groups[1].Value)) { Foreground = BrushFrom("#1976D2") };
                    if (Uri.TryCreate(link.Groups[2].Value, UriKind.Absolute, out var uri))
                    {
                        hyperlink.NavigateUri = uri;
                        hyperlink.RequestNavigate += (_, args) => System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(args.Uri.AbsoluteUri) { UseShellExecute = true });
                    }
                    inlines.Add(hyperlink);
                }
            }
            position = match.Index + match.Length;
        }
        if (position < text.Length) inlines.Add(new Run(text[position..]));
    }

    private static int CountLines(string text) => string.IsNullOrEmpty(text) ? 0 : text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n').Length;

    private static Brush BrushFrom(string color) => (Brush)new BrushConverter().ConvertFromString(color)!;
}
