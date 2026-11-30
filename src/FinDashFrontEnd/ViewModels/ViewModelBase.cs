using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace FinDashFrontEnd.ViewModels;

public abstract partial class ViewModelBase : ObservableObject
{
    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool hasError;

    partial void OnErrorMessageChanged(string? value) => HasError = !string.IsNullOrEmpty(value);

    protected static Task GoToAsync(string route) => Shell.Current.GoToAsync(route);

    /// <summary>
    /// Ejecuta una llamada a la API. Si falla (sin red, 503, etc.), muestra el error en la
    /// pantalla en vez de cerrar la app. Devuelve false si falló.
    /// </summary>
    protected async Task<bool> TryAsync(Func<Task> action, string context)
    {
        try
        {
            await action();
            return true;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"{context} {ex.Message}";
            return false;
        }
    }

    [RelayCommand]
    protected virtual Task BackAsync() => GoToAsync("..");
}
