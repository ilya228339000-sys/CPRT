using System.Windows;

namespace AutoPartsApp.Services;

public enum AppTheme { Light, Dark, Pink }

public class ThemeService
{
    private AppTheme _current = AppTheme.Light;
    public AppTheme Current => _current;

    public event Action<AppTheme>? ThemeChanged;

    public void Apply(AppTheme theme)
    {
        _current = theme;
        var dict = new ResourceDictionary();

        switch (theme)
        {
            case AppTheme.Dark:
                dict["AppBackground"]      = MakeBrush("#1E1E1E");
                dict["SidebarBackground"]  = MakeBrush("#252526");
                dict["SidebarBorder"]      = MakeBrush("#3C3C3C");
                dict["ContentBackground"]  = MakeBrush("#2D2D30");
                dict["PrimaryText"]        = MakeBrush("#FFFFFF");
                dict["SecondaryText"]      = MakeBrush("#AAAAAA");
                dict["AccentColor"]        = MakeBrush("#0078D4");
                dict["NavHover"]           = MakeBrush("#3E3E42");
                dict["CardBackground"]     = MakeBrush("#3C3C3C");
                dict["BorderColor"]        = MakeBrush("#555555");
                dict["DataGridAltRow"]     = MakeBrush("#2A2A2A");
                dict["DataGridRow"]        = MakeBrush("#2D2D30");
                break;

            case AppTheme.Pink:
                dict["AppBackground"]      = MakeBrush("#FFF0F5");
                dict["SidebarBackground"]  = MakeBrush("#FCE4EC");
                dict["SidebarBorder"]      = MakeBrush("#F48FB1");
                dict["ContentBackground"]  = MakeBrush("#FFFFFF");
                dict["PrimaryText"]        = MakeBrush("#880E4F");
                dict["SecondaryText"]      = MakeBrush("#AD1457");
                dict["AccentColor"]        = MakeBrush("#E91E63");
                dict["NavHover"]           = MakeBrush("#F8BBD9");
                dict["CardBackground"]     = MakeBrush("#FCE4EC");
                dict["BorderColor"]        = MakeBrush("#F48FB1");
                dict["DataGridAltRow"]     = MakeBrush("#FFF0F5");
                dict["DataGridRow"]        = MakeBrush("#FFFFFF");
                break;

            default: // Light
                dict["AppBackground"]      = MakeBrush("#FFFFFF");
                dict["SidebarBackground"]  = MakeBrush("#F5F5F5");
                dict["SidebarBorder"]      = MakeBrush("#DDDDDD");
                dict["ContentBackground"]  = MakeBrush("#FFFFFF");
                dict["PrimaryText"]        = MakeBrush("#212121");
                dict["SecondaryText"]      = MakeBrush("#666666");
                dict["AccentColor"]        = MakeBrush("#1565C0");
                dict["NavHover"]           = MakeBrush("#E8EAF6");
                dict["CardBackground"]     = MakeBrush("#F5F5F5");
                dict["BorderColor"]        = MakeBrush("#DDDDDD");
                dict["DataGridAltRow"]     = MakeBrush("#F5F5F5");
                dict["DataGridRow"]        = MakeBrush("#FFFFFF");
                break;
        }

        // Заменяем словарь тем в ресурсах приложения
        var app = Application.Current;
        var existing = app.Resources.MergedDictionaries
            .FirstOrDefault(d => d.Contains("AppBackground"));
        if (existing != null)
            app.Resources.MergedDictionaries.Remove(existing);
        app.Resources.MergedDictionaries.Add(dict);

        ThemeChanged?.Invoke(theme);
    }

    private static System.Windows.Media.SolidColorBrush MakeBrush(string hex)
    {
        var color = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(hex);
        return new System.Windows.Media.SolidColorBrush(color);
    }
}
