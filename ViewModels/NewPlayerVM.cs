using HangMan.Commands;
using HangMan.Models;
using HangMan.Services;
using HangMan.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace HangMan.ViewModels
{
    public class NewPlayerVM : INotifyPropertyChanged
    {
        private Player currentPerson;
        private ICommand addCommand;
        private readonly PlayersManagement management;
        public event PropertyChangedEventHandler PropertyChanged;

        public NewPlayerVM()
        {
            PlayersList = new ObservableCollection<Player> { };
            CurrentPerson = new Player();
            management = new PlayersManagement(PlayersList);
        }

        public ObservableCollection<Player> PlayersList { get; set; }

        public Player CurrentPerson
        {
            get => currentPerson;
            set
            {
                if (currentPerson == value)
                {
                    return;
                }

                currentPerson = value;
                NotifyPropertyChanged("CurrentPerson");
            }
        }

        public ICommand AddCommand
        {
            get
            {
                if (addCommand == null)
                {
                    addCommand = new RelayCommand(Add);
                }
                return addCommand;
            }
        }
        private void Add(object[] msg)
        {
            CurrentPerson.Avatar = msg[0].ToString().Split('/').Last();
            CurrentPerson.Avatar = "/HangMan;Component/Photos/Avatars/" + CurrentPerson.Avatar;
            management.NewPlayer(CurrentPerson);

            //close the NewPlayer window and open back the FirstWindow 
            FirstWindow obj = new FirstWindow();
            obj.Show();
            (msg[1] as NewPlayer).Close();
        }


        private void NotifyPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
