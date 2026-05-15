using AutoPartsApp.ViewModels;
using System.Windows.Controls;

namespace AutoPartsApp.Views;

public partial class StockView : UserControl
{
    public StockView(StockViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
        Loaded += async (_, _) => await vm.LoadAsync();
    }

    public StockView()
    {
        InitializeComponent();
        DataContextChanged += async (_, e) =>
        {
            if (e.NewValue is StockViewModel vm)
                await vm.LoadAsync();
        };
    }

    private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is StockViewModel vm)
            vm.OnSelectionChanged();
    }
}
