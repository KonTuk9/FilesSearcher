using CommunityToolkit.Mvvm.Input;
using FilesSearcher.Interop;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using WinRT;

namespace FilesSearcher.Commands
{
    public class OpenFileCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove {  CommandManager.RequerySuggested -= value; }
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

            ShellHelper.OpenFile(path);
        }
    }
}
