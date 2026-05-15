using AutoPartsApp.ViewModels;
using System.Windows.Controls;

namespace AutoPartsApp.Views;

public partial class NotificationsView : UserControl
{
    public NotificationsView(NotificationsViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
        vm.Refresh();
    }

    public NotificationsView()
    {
        InitializeComponent();
        DataContextChanged += (_, e) =>
        {
            if (e.NewValue is NotificationsViewModel vm) vm.Refresh();
        };
    }
}
