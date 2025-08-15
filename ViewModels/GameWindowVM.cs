using HangMan.Commands;
using HangMan.Models;
using HangMan.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;

namespace HangMan.ViewModels
{
    public class GameWindowVM : INotifyPropertyChanged
    {
        private Player selectedPlayer;
        private Game selectedGame;
        private readonly Functions functions;
        private ObservableCollection<string> mistakesCount;
        private ObservableCollection<Tuple<string, bool>> buttons;
        private RelayCommand newGamecommand;
        private RelayCommand saveGamecommand;
        private RelayCommand letterClickedcommand;
        private RelayCommand stopCommand;
        private RelayCommand startCommand;
        private string hangManStatus;
        public event PropertyChangedEventHandler PropertyChanged;
        private SerializationActions actions;
        private readonly TimerFunctions timerFunctions;

        public string NewCategory { get; set; }
        public ObjectToSerialize Obj { get; set; }
        public ObservableCollection<Tuple<string, bool>> Buttons
        {
            get => buttons;
            set
            {
                buttons = value;
                NotifyPropertyChanged("Buttons");
            }
        }
        public ObservableCollection<string> MistakesCount
        {
            get
            {
                if (mistakesCount == null)
                {
                    mistakesCount = new ObservableCollection<string>(Enumerable.Repeat("/HangMan;Component/Photos/Empty.png", 6));
                }
                return mistakesCount;
            }
            set
            {
                if (value == null)
                {
                    mistakesCount = new ObservableCollection<string>(Enumerable.Repeat("/HangMan;Component/Photos/Empty.png", 6));
                }
                else
                {
                    for (int i = 0; i < mistakesCount.Count; i++)
                    {
                        if (mistakesCount[i] != "/HangMan;Component/Photos/Close.png")
                        {
                            mistakesCount[i] = "/HangMan;Component/Photos/Close.png";
                            break;
                        }
                    }
                }
                NotifyPropertyChanged("MistakesCount");
            }
        }

        public GameWindowVM()
        {
            functions = new Functions();
            timerFunctions = new TimerFunctions(functions);
            functions.SetTimer(timerFunctions);
            functions.SetGame(this);
            Buttons = new ObservableCollection<Tuple<string, bool>>();
            Buttons = functions.SetButtons(false, new List<string>());
            NewCategory = "All Categories";
        }

        public Player SelectedPlayer
        {
            get => selectedPlayer;
            set
            {
                selectedPlayer = value;
                actions = new SerializationActions(selectedPlayer);
                NotifyPropertyChanged("SelectedPlayer");
            }
        }
        public Game SelectedGame
        {
            get => selectedGame;
            set
            {
                selectedGame = value;
                for (int i = 0; i < selectedGame.NumberOfMistakes; i++)
                {
                    MistakesCount = new ObservableCollection<string>();
                }

                HangManStatus = functions.ChangeMistakesCount(SelectedGame.NumberOfMistakes);
                NewCategory = SelectedGame.WordCategory;

                NotifyPropertyChanged("SelectedGame");
            }
        }
        public string HangManStatus
        {
            get
            {
                if (hangManStatus == null)
                {
                    hangManStatus = "/HangMan;Component/Photos/Hangman/0.jpg";
                }
                return hangManStatus;
            }
            set
            {
                hangManStatus = value;
                NotifyPropertyChanged("HangManStatus");
            }
        }

        public ICommand SaveGameCommand
        {
            get
            {
                if (saveGamecommand == null)
                {
                    saveGamecommand = new RelayCommand(SaveGame);
                }
                return saveGamecommand;
            }
        }
        public ICommand LetterClicked
        {
            get
            {
                if (letterClickedcommand == null)
                {
                    letterClickedcommand = new RelayCommand(functions.Letter);
                }

                return letterClickedcommand;
            }
        }
        public ICommand NewGameCommand
        {
            get
            {
                if (newGamecommand == null)
                {
                    newGamecommand = new RelayCommand(functions.NewGame);
                }
                return newGamecommand;
            }
        }
        public ICommand StartCommand
        {
            get
            {
                if (startCommand == null)
                {
                    startCommand = new RelayCommand(timerFunctions.StartTimer);
                }
                return startCommand;
            }
        }
        public ICommand StopCommand
        {
            get
            {
                if (stopCommand == null)
                {
                    stopCommand = new RelayCommand(timerFunctions.StopTimer);
                }
                return stopCommand;
            }
        }

        private void SaveGame()
        {
            if (SelectedGame.Id >= Obj.ListOfGames.Count)
            {
                Obj.ListOfGames.Add(SelectedGame);
            }
            else
            {
                Obj.ListOfGames[SelectedGame.Id] = SelectedGame;
            }
            actions.SerializeObject(Obj);
        }

        private void NotifyPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
