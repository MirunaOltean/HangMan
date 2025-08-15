using System;
using System.Windows.Input;

namespace HangMan.Commands
{
    public class RelayCommandBase
    {

        public event EventHandler CanExecuteChanged
        {
            add
            {
                CommandManager.RequerySuggested += value;
            }

            remove
            {
                CommandManager.RequerySuggested -= value;
            }
        }

        public bool CanExecute(object parameter)
        {
            return true;
        }
    }
}