using HangMan.Models;
using HangMan.Services;
using HangMan.ViewModels;
using System;
using System.Windows;
using System.Windows.Media.Imaging;

namespace HangMan.Views
{
    public partial class FirstWindow : Window
    {
        private readonly PlayersManagement management;
        private NewPlayer newPlayer;

        public FirstWindow()
        {
            InitializeComponent();
            management = new PlayersManagement((DataContext as
                FirstWindowVM).PlayersList);
            (DataContext as FirstWindowVM).Button = false;
        }
        private void BtnNew_Click(object sender, RoutedEventArgs e)
        {
            newPlayer = new NewPlayer();
            newPlayer.Show();
            Close();
        }
        private void BtnPlay_Click(object sender, RoutedEventArgs e)
        {
            ObjectToSerialize obj = (DataContext as FirstWindowVM).Obj;
            if (obj.ListOfGames.Count > 0)
            {
                ListWindow list = new ListWindow(listboxPlayers.SelectedItem as Player, obj);
                list.Show();
            }
            else
            {
                GameWindow game = new GameWindow(listboxPlayers.SelectedItem as Player, null,obj);
                game.Show();
            }
            Close();
        }
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void ListboxPlayers_PreviewMouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (listboxPlayers.SelectedItems.Count == 1)
            {
                (DataContext as FirstWindowVM).Button = true;
                Player selectedPlayer = listboxPlayers.SelectedItem as Player;
                // Av= myFunctions.ChangeAvatar(selectedPlayer.Avatar.ToString());
            }
        }
    }
}
