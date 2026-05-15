using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using AutoPartsApp.Services;

namespace AutoPartsApp.ViewModels;

public abstract class BaseViewModel : INotifyPropertyChanged
{
    private bool _isLoading;
    public IAnimationService? AnimationService { get; set; }

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Индикатор загрузки данных
    /// </summary>
    public bool IsLoading
    {
        get => _isLoading;
        set => SetField(ref _isLoading, value);
    }

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(name);
        return true;
    }

    /// <summary>
    /// Выполнить операцию с показом индикатора загрузки
    /// </summary>
    protected async Task ExecuteWithLoadingAsync(Func<Task> operation, FrameworkElement? container = null, string? loadingText = null)
    {
        if (IsLoading) return;

        try
        {
            IsLoading = true;
            
            if (container != null && AnimationService != null)
            {
                if (!string.IsNullOrEmpty(loadingText))
                    AnimationService.ShowLoadingIndicator(container, loadingText);
                else
                    AnimationService.ShowLoadingIndicator(container);
            }

            await operation();
        }
        finally
        {
            IsLoading = false;
            
            if (container != null && AnimationService != null)
            {
                AnimationService.HideLoadingIndicator(container);
            }
        }
    }

    /// <summary>
    /// Выполнить операцию с показом индикатора загрузки и возвратом результата
    /// </summary>
    protected async Task<T> ExecuteWithLoadingAsync<T>(Func<Task<T>> operation, FrameworkElement? container = null, string? loadingText = null)
    {
        if (IsLoading) return default(T)!;

        try
        {
            IsLoading = true;
            
            if (container != null && AnimationService != null)
            {
                if (!string.IsNullOrEmpty(loadingText))
                    AnimationService.ShowLoadingIndicator(container, loadingText);
                else
                    AnimationService.ShowLoadingIndicator(container);
            }

            return await operation();
        }
        finally
        {
            IsLoading = false;
            
            if (container != null && AnimationService != null)
            {
                AnimationService.HideLoadingIndicator(container);
            }
        }
    }
}
