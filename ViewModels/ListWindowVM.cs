using HangMan.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HangMan.ViewModels
{
    public class ListWindowVM : INotifyPropertyChanged
    {
        private Game selectedGame;
        private ObservableCollection<Game> currentGames;
        public ObservableCollection<Game> CurrentGames {
            get => currentGames;
            set
            {
                currentGames = value;
                NotifyPropertyChanged("CurrentGames");
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;

        public Game SelectedGame
        {
            get => selectedGame;
            set
            {
                selectedGame = value;
                NotifyPropertyChanged("SelectedGame");
            }
        }


        private void NotifyPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
