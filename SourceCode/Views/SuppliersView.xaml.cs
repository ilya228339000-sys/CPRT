using AutoPartsApp.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace AutoPartsApp.Views;

public partial class SuppliersView : UserControl
{
    public SuppliersView(SuppliersViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
        Loaded += async (_, _) => await vm.LoadAsync();
    }

    public SuppliersView()
    {
        InitializeComponent();
        DataContextChanged += async (_, e) =>
        {
            if (e.NewValue is SuppliersViewModel vm)
                await vm.LoadAsync();
        };
    }
}
