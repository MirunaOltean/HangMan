using HangMan.Models;
using System.Windows;
using System.Windows.Controls;
using HangMan.ViewModels;

namespace HangMan.Views
{
    public partial class GameWindow : Window
    {
        public GameWindow(Player player, ObjectToSerialize obj, object game)
        {
            InitializeComponent();

            (DataContext as GameWindowVM).Obj = obj ?? new ObjectToSerialize();
            (DataContext as GameWindowVM).SelectedPlayer = player;

            if ((game as Game) == null)
            {
                AllCategories.IsChecked = true;
                if ((DataContext as GameWindowVM).NewGameCommand.CanExecute(null))
                {
                    (DataContext as GameWindowVM).NewGameCommand.Execute(NewGame);
                }
            }
            else
            {
                (DataContext as GameWindowVM).SelectedGame = game as Game;
                if ((DataContext as GameWindowVM).SelectedGame.WordCategory == "All Categories")
                {
                    (Categories.Items[0] as MenuItem).IsChecked = true;
                }
                else
                {
                    for (int i = 0; i < Categories.Items.Count; i++)
                    {
                        if ((Categories.Items[i] as MenuItem).Name == (DataContext as GameWindowVM).SelectedGame.WordCategory)
                        {
                            (Categories.Items[i] as MenuItem).IsChecked = true;
                        }
                    }
                }
            }
        }

        private void Statistics_Click(object sender, RoutedEventArgs e)
        {
            StatisticsWindow w = new StatisticsWindow();
            w.Show();
        }
        private void OpenGame_Click(object sender, RoutedEventArgs e)
        {
            ListWindow listWindow = new ListWindow((DataContext as GameWindowVM).SelectedPlayer, (DataContext as GameWindowVM).Obj);
            listWindow.Show();
            Close();
        }
        private void Categories_Click(object sender, RoutedEventArgs e)
        {
            if ((e.Source as MenuItem).IsChecked)
            {
                //label
                (DataContext as GameWindowVM).NewCategory = (e.Source as MenuItem).Name != "AllCategories" ? (e.Source as MenuItem).Name : "All Categories";
            }

            if ((DataContext as GameWindowVM).NewCategory == "All Categories")
            {
                (Categories.Items[0] as MenuItem).IsChecked = true;
            }
            else (Categories.Items[0] as MenuItem).IsChecked = false;

            for (int i = 1; i < Categories.Items.Count; i++)
            {
                if ((Categories.Items[i] as MenuItem).Name == (DataContext as GameWindowVM).NewCategory)
                {
                    (Categories.Items[i] as MenuItem).IsChecked = true;
                }
                else (Categories.Items[i] as MenuItem).IsChecked = false;
            }

        }
        private void ExitGame_Click(object sender, RoutedEventArgs e)
        {
            FirstWindow w = new FirstWindow();
            w.Show();
            Close();
        }
        private void About_Click(object sender, RoutedEventArgs e)
        {
            AboutWindow a = new AboutWindow();
            a.Show();
        }

    }
}
