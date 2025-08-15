using HangMan.Models;
using HangMan.ViewModels;
using System;
using System.Windows.Input;

namespace HangMan.Commands
{
    public class RelayCommand : RelayCommandBase, ICommand
    {
        private readonly Action<object[]> commandTask;
        private readonly Action<object> action;
        private readonly Action saveGame;
        private Action<GameWindowVM> startTimer;

        public RelayCommand(Action<object[]> add)
        {
            commandTask = add;
        }

        public RelayCommand(Action<object> remove)
        {
            action = remove;
        }

        public RelayCommand(Action saveGame)
        {
            this.saveGame = saveGame;
        }

        public RelayCommand(Action<GameWindowVM> startTimer)
        {
            this.startTimer = startTimer;
        }

        public void Execute(object parameter)
        {
            commandTask?.Invoke((object[])parameter);
            action?.Invoke(parameter);
            saveGame?.Invoke();
            startTimer?.Invoke(parameter as GameWindowVM);
        }
    }
}