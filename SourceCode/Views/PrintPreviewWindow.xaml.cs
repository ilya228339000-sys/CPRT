using System.IO;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Xps;
using System.Windows.Xps.Packaging;

namespace AutoPartsApp.Views;

public partial class PrintPreviewWindow : Window
{
    private XpsDocument? _xpsDoc;
    private string? _tempFile;
    private string _orderNumber = string.Empty;

    public PrintPreviewWindow()
    {
        InitializeComponent();
        Closed += (_, _) => CleanUp();
    }

    public void LoadDocument(FlowDocument flowDoc, string orderNumber)
    {
        _orderNumber = orderNumber;
        OrderTitle.Text = $"Заказ № {orderNumber}";

        // Записываем во временный XPS-файл
        _tempFile = Path.Combine(Path.GetTempPath(), $"order_{Guid.NewGuid():N}.xps");

        _xpsDoc = new XpsDocument(_tempFile, FileAccess.ReadWrite);
        var writer = XpsDocument.CreateXpsDocumentWriter(_xpsDoc);

        var paginator = ((IDocumentPaginatorSource)flowDoc).DocumentPaginator;
        paginator.PageSize = new Size(flowDoc.PageWidth > 0 ? flowDoc.PageWidth : 793, 1122);
        writer.Write(paginator);

        DocViewer.Document = _xpsDoc.GetFixedDocumentSequence();
    }

    private void PrintBtn_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new System.Windows.Controls.PrintDialog();
        if (dialog.ShowDialog() != true) return;

        var doc = DocViewer.Document;
        if (doc == null) return;

        dialog.PrintDocument(doc.DocumentPaginator, $"Заказ {_orderNumber}");
    }

    private void CloseBtn_Click(object sender, RoutedEventArgs e) => Close();

    private void CleanUp()
    {
        DocViewer.Document = null;
        _xpsDoc?.Close();
        _xpsDoc = null;

        if (_tempFile != null && File.Exists(_tempFile))
        {
            try { File.Delete(_tempFile); } catch { }
            _tempFile = null;
        }
    }
}
