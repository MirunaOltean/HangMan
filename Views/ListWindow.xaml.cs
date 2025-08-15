using HangMan.Models;
using HangMan.ViewModels;
using System.Data.Linq;
using System.Windows;


namespace HangMan.Views
{

    public partial class ListWindow : Window
    {
        private readonly Player currentPlayer;
        ObjectToSerialize obj;
        public ListWindow(Player player, ObjectToSerialize myGames)
        {
            InitializeComponent();
            currentPlayer = player;
            obj = myGames;

            (DataContext as ListWindowVM).CurrentGames = myGames.ListOfGames;
        }

        private void BtnNew_Click(object sender, RoutedEventArgs e)
        {
            GameWindow wind = new GameWindow(currentPlayer,obj, null);
            wind.Show();
            Close();
        }

        private void BtnPlay_Click(object sender, RoutedEventArgs e)
        {
            GameWindow wind = new GameWindow(currentPlayer,obj, (DataContext as ListWindowVM).SelectedGame);
            wind.Show();
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            FirstWindow w = new FirstWindow();
            w.Show();
            Close();
        }


    }
}
