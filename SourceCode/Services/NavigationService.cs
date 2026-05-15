using AutoPartsApp.ViewModels;

namespace AutoPartsApp.Services;

public class NavigationService
{
    private readonly MainViewModel _mainViewModel;

    public NavigationService(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    public void NavigateTo(BaseViewModel viewModel)
    {
        _mainViewModel.CurrentView = viewModel;
    }
}
