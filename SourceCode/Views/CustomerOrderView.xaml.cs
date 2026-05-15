using AutoPartsApp.ViewModels;
using System.Windows.Controls;
using System.Windows.Input;

namespace AutoPartsApp.Views;

public partial class CustomerOrderView : UserControl
{
    public CustomerOrderView(CustomerOrderViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
        Loaded += async (_, _) => await vm.LoadAsync();
    }

    public CustomerOrderView()
    {
        InitializeComponent();
        DataContextChanged += async (_, e) =>
        {
            if (e.NewValue is CustomerOrderViewModel vm)
                await vm.LoadAsync();
        };
    }

    // Двойной клик по каталогу — добавить в корзину
    private void Catalog_DoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is CustomerOrderViewModel vm)
            if (vm.AddToCartCommand.CanExecute(null))
                vm.AddToCartCommand.Execute(null);
    }
}
