using AutoPartsApp.ViewModels;
using System.Windows.Controls;

namespace AutoPartsApp.Views;

public partial class AdminView : UserControl
{
    public AdminView(AdminViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
        Loaded += (_, _) => vm.Load();
    }

    public AdminView()
    {
        InitializeComponent();
        DataContextChanged += (_, e) =>
        {
            if (e.NewValue is AdminViewModel vm) vm.Load();
        };
    }
}
