using Avalonia.Controls;
using Avalonia.Input;
using OsEmulator.ViewModels;

namespace OsEmulator.Desktop.Views;

public partial class FileExplorerView : UserControl
{
    public FileExplorerView() => InitializeComponent();

    private void OnItemDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (sender is ListBox { SelectedItem: FsItem item } &&
            DataContext is FileExplorerViewModel vm)
        {
            vm.OpenFileCommand.Execute(item);
        }
    }
}
