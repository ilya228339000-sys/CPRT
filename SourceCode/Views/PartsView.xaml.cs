using AutoPartsApp.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace AutoPartsApp.Views;

public partial class PartsView : UserControl
{
    public PartsView(PartsViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
        Loaded += async (_, _) => await vm.LoadAsync();
    }

    public PartsView()
    {
        InitializeComponent();
        DataContextChanged += async (_, e) =>
        {
            if (e.NewValue is PartsViewModel vm)
                await vm.LoadAsync();
        };
    }
}
