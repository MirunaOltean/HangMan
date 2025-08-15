using HangMan.Commands;
using HangMan.Models;
using HangMan.Services;
using HangMan.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace HangMan.ViewModels
{
    public class FirstWindowVM : INotifyPropertyChanged
    {
        private RelayCommand deleteCommand;
        private Player selectedPlayer;
        private readonly PlayersManagement management;
        private SerializationActions actions;
        private bool button;

        public FirstWindowVM()
        {
            PlayersList = new ObservableCollection<Player>() { };
            management = new PlayersManagement(PlayersList);
            selectedPlayer = new Player();

            string[] A = Directory.GetDirectories(".\\Players\\");
            for (int i = 0; i < A.Length; i++)
            {
                if (Directory.Exists(A[i]))
                {
                    StreamReader Textfile = new StreamReader(A[i] + "\\Info.txt");
                    Player player = new Player()
                    {
                        Name = Textfile.ReadLine(),
                        Avatar = Textfile.ReadLine()
                    };

                  
                    PlayersList.Add(player);
                }
            }
        }
        public ObjectToSerialize Obj { get; set; }
        public ObservableCollection<Player> PlayersList { get; set; }
        public Player SelectedPlayer
        {
            get => selectedPlayer;
            set
            {
                selectedPlayer = value;
                if (selectedPlayer != null)
                {
                    actions = new SerializationActions(selectedPlayer);
                    Obj = new ObjectToSerialize
                    {
                        ListOfGames = actions.DeserializeObject()
                    };
                    actions.SerializeObject(Obj);
                }
                NotifyPropertyChanged("SelectedPlayer");
            }
        }
        public bool Button
        {
            get => button;
            set
            {
                button = value;
                NotifyPropertyChanged("Button");
            }
        }

        public ICommand DeleteCommand
        {
            get
            {
                if (deleteCommand == null)
                {
                    deleteCommand = new RelayCommand(Delete);
                }

                return deleteCommand;
            }
        }
        private void Delete(object commandParameter)
        {
            management.RemovePlayer(commandParameter as Player);
            Button = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
