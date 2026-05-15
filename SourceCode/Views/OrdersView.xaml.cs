using AutoPartsApp.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace AutoPartsApp.Views;

public partial class OrdersView : UserControl
{
    public OrdersView(OrdersViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
        Loaded += async (_, _) => await vm.LoadAsync();
    }

    public OrdersView()
    {
        InitializeComponent();
        DataContextChanged += async (_, e) =>
        {
            if (e.NewValue is OrdersViewModel vm)
                await vm.LoadAsync();
        };
    }
}
