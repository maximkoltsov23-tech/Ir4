using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;

namespace LumaChat.Services;

public sealed class DialogService : IDialogService
{
    public string? PickFileToSend()
    {
        if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop ||
            desktop.MainWindow is null)
        {
            return null;
        }

        var dialog = new OpenFileDialog
        {
            Title = "Выберите файл",
            AllowMultiple = false
        };

        return dialog.ShowAsync(desktop.MainWindow).GetAwaiter().GetResult()?.FirstOrDefault();
    }
}
