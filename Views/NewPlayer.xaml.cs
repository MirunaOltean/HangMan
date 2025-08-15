using HangMan.Models;
using HangMan.Services;
using HangMan.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HangMan.Views
{
    public partial class NewPlayer : Window
    {
        private readonly Functions myFunctions;
        public NewPlayer()
        {
            InitializeComponent();
            myFunctions = new Functions();
            Avatar.Source = new BitmapImage(new Uri(myFunctions.ChangeAvatar("right"), UriKind.Relative));
        }
        private void Right_Click(object sender, RoutedEventArgs e)
        {
            Avatar.Source = new BitmapImage(new Uri(myFunctions.ChangeAvatar("right"), UriKind.Relative));
        }
        private void Left_Click(object sender, RoutedEventArgs e)
        {
            Avatar.Source = new BitmapImage(new Uri(myFunctions.ChangeAvatar("left"), UriKind.Relative));
        }
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            FirstWindow w = new FirstWindow();
            w.Show();
            Close();
        }
    }
}
