using AutoPartsApp.Models;
using AutoPartsApp.Views;
using System.Printing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace AutoPartsApp.Services;

public static class PrintService
{
    public static void PreviewOrder(Order order)
    {
        var doc = BuildDocument(order, 793); // A4 ширина ~210мм при 96dpi
        var preview = new PrintPreviewWindow();
        preview.LoadDocument(doc, order.OrderNumber);
        preview.ShowDialog();
    }

    public static void PrintOrder(Order order)
    {
        var dialog = new PrintDialog();
        if (dialog.ShowDialog() != true) return;

        var doc = BuildDocument(order, dialog.PrintableAreaWidth);
        var paginator = ((IDocumentPaginatorSource)doc).DocumentPaginator;
        dialog.PrintDocument(paginator, $"Заказ {order.OrderNumber}");
    }

    public static FlowDocument BuildDocument(Order order, double pageWidth)
    {
        var doc = new FlowDocument
        {
            PageWidth = pageWidth,
            PagePadding = new Thickness(60, 50, 60, 50),
            ColumnWidth = double.MaxValue,
            FontFamily = new FontFamily("Segoe UI"),
            FontSize = 11
        };

        // Заголовок
        doc.Blocks.Add(new Paragraph(new Run("ЗАКАЗ НА ПОСТАВКУ ЗАПЧАСТЕЙ"))
        {
            FontSize = 18,
            FontWeight = FontWeights.Bold,
            TextAlignment = TextAlignment.Center,
            Margin = new Thickness(0, 0, 0, 4)
        });

        doc.Blocks.Add(new Paragraph(new Run($"№ {order.OrderNumber}"))
        {
            FontSize = 14,
            TextAlignment = TextAlignment.Center,
            Foreground = Brushes.DimGray,
            Margin = new Thickness(0, 0, 0, 20)
        });

        // Разделитель
        doc.Blocks.Add(new BlockUIContainer(new Separator { Margin = new Thickness(0, 0, 0, 16) }));

        // Реквизиты заказа
        var infoTable = new Table { CellSpacing = 0 };
        infoTable.Columns.Add(new TableColumn { Width = new GridLength(160) });
        infoTable.Columns.Add(new TableColumn { Width = new GridLength(1, GridUnitType.Star) });
        var infoGroup = new TableRowGroup();
        infoTable.RowGroups.Add(infoGroup);

        AddInfoRow(infoGroup, "Поставщик:", order.Supplier?.Name ?? "—");
        AddInfoRow(infoGroup, "Статус:", StatusLabel(order.Status));
        AddInfoRow(infoGroup, "Дата создания:", order.CreatedAt.ToString("dd.MM.yyyy HH:mm"));
        AddInfoRow(infoGroup, "Сумма заказа:", $"{order.TotalAmount:N2} ₽");

        doc.Blocks.Add(infoTable);
        doc.Blocks.Add(new Paragraph { Margin = new Thickness(0, 12, 0, 8) });

        // Заголовок таблицы позиций
        doc.Blocks.Add(new Paragraph(new Run("Состав заказа"))
        {
            FontSize = 13,
            FontWeight = FontWeights.SemiBold,
            Margin = new Thickness(0, 0, 0, 8)
        });

        // Таблица позиций
        var table = new Table { CellSpacing = 0, BorderBrush = Brushes.LightGray, BorderThickness = new Thickness(1) };
        table.Columns.Add(new TableColumn { Width = new GridLength(30) });   // №
        table.Columns.Add(new TableColumn { Width = new GridLength(90) });   // Артикул
        table.Columns.Add(new TableColumn { Width = new GridLength(1, GridUnitType.Star) }); // Наименование
        table.Columns.Add(new TableColumn { Width = new GridLength(55) });   // Кол-во
        table.Columns.Add(new TableColumn { Width = new GridLength(80) });   // Цена
        table.Columns.Add(new TableColumn { Width = new GridLength(90) });   // Сумма

        var headerGroup = new TableRowGroup();
        table.RowGroups.Add(headerGroup);
        var headerRow = new TableRow { Background = new SolidColorBrush(Color.FromRgb(21, 101, 192)) };
        headerGroup.Rows.Add(headerRow);
        AddHeaderCell(headerRow, "№", TextAlignment.Center);
        AddHeaderCell(headerRow, "Артикул");
        AddHeaderCell(headerRow, "Наименование");
        AddHeaderCell(headerRow, "Кол-во", TextAlignment.Center);
        AddHeaderCell(headerRow, "Цена, ₽", TextAlignment.Right);
        AddHeaderCell(headerRow, "Сумма, ₽", TextAlignment.Right);

        var bodyGroup = new TableRowGroup();
        table.RowGroups.Add(bodyGroup);

        int idx = 1;
        foreach (var item in order.Items)
        {
            var row = new TableRow
            {
                Background = idx % 2 == 0
                    ? new SolidColorBrush(Color.FromRgb(245, 245, 245))
                    : Brushes.White
            };
            bodyGroup.Rows.Add(row);
            AddCell(row, idx.ToString(), TextAlignment.Center);
            AddCell(row, item.Part?.Article ?? "—");
            AddCell(row, item.Part?.Name ?? "—");
            AddCell(row, item.Quantity.ToString(), TextAlignment.Center);
            AddCell(row, $"{item.UnitPrice:N2}", TextAlignment.Right);
            AddCell(row, $"{item.Quantity * item.UnitPrice:N2}", TextAlignment.Right);
            idx++;
        }

        // Итоговая строка
        var totalRow = new TableRow { Background = new SolidColorBrush(Color.FromRgb(227, 242, 253)) };
        bodyGroup.Rows.Add(totalRow);
        var totalCell = new TableCell(new Paragraph(new Run("ИТОГО:"))
        {
            FontWeight = FontWeights.Bold,
            TextAlignment = TextAlignment.Right,
            Margin = new Thickness(4, 3, 4, 3)
        })
        { ColumnSpan = 5 };
        totalRow.Cells.Add(totalCell);
        AddCell(totalRow, $"{order.TotalAmount:N2}", TextAlignment.Right, bold: true);

        doc.Blocks.Add(table);

        // Подпись
        doc.Blocks.Add(new Paragraph { Margin = new Thickness(0, 24, 0, 0) });
        doc.Blocks.Add(new Paragraph(new Run($"Документ сформирован: {DateTime.Now:dd.MM.yyyy HH:mm}"))
        {
            Foreground = Brushes.Gray,
            FontSize = 9,
            TextAlignment = TextAlignment.Right
        });

        return doc;
    }

    private static void AddInfoRow(TableRowGroup group, string label, string value)
    {
        var row = new TableRow();
        group.Rows.Add(row);
        row.Cells.Add(new TableCell(new Paragraph(new Run(label))
        {
            FontWeight = FontWeights.SemiBold,
            Margin = new Thickness(0, 2, 8, 2)
        }));
        row.Cells.Add(new TableCell(new Paragraph(new Run(value))
        {
            Margin = new Thickness(0, 2, 0, 2)
        }));
    }

    private static void AddHeaderCell(TableRow row, string text,
        TextAlignment align = TextAlignment.Left)
    {
        row.Cells.Add(new TableCell(new Paragraph(new Run(text))
        {
            FontWeight = FontWeights.Bold,
            Foreground = Brushes.White,
            TextAlignment = align,
            Margin = new Thickness(4, 4, 4, 4)
        })
        { BorderBrush = Brushes.SteelBlue, BorderThickness = new Thickness(0, 0, 1, 0) });
    }

    private static void AddCell(TableRow row, string text,
        TextAlignment align = TextAlignment.Left, bool bold = false)
    {
        row.Cells.Add(new TableCell(new Paragraph(new Run(text))
        {
            TextAlignment = align,
            FontWeight = bold ? FontWeights.Bold : FontWeights.Normal,
            Margin = new Thickness(4, 3, 4, 3)
        })
        { BorderBrush = Brushes.LightGray, BorderThickness = new Thickness(0, 0, 1, 1) });
    }

    private static string StatusLabel(string status) => status switch
    {
        "new"        => "Новый",
        "processing" => "В обработке",
        "completed"  => "Выполнен",
        "cancelled"  => "Отменён",
        _            => status
    };
}
