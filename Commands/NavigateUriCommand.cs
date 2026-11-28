using System.Diagnostics;
using System.Windows.Input;

namespace FilesSearcher.Commands
{
    internal class NavigateUriCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter)
        {
            return parameter is string path && !string.IsNullOrWhiteSpace(path);
        }

        public void Execute(object? parameter)
        {
            if (parameter is not string path)
            {
                throw new InvalidOperationException();
            }

            Process.Start(new ProcessStartInfo(path)
            {
                UseShellExecute = true
            });
        }
    }
}