using AutoPartsApp.ViewModels;
using System.Windows.Controls;

namespace AutoPartsApp.Views;

public partial class ThemeView : UserControl
{
    public ThemeView(ThemeViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
    }

    public ThemeView()
    {
        InitializeComponent();
    }
}
