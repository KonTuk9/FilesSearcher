using FilesSearcher.Interop;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace FilesSearcher.Commands
{
    public class CopyTextCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter)
        {
            return parameter is string str && !string.IsNullOrWhiteSpace(str);
        }

        public void Execute(object? parameter)
        {
            if (parameter is not string str)
            {
                throw new InvalidOperationException();
            }

            Clipboard.SetText(str);
        }
    }
}
