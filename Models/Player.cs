
using System.ComponentModel;

namespace HangMan.Models
{
    public class Player : INotifyPropertyChanged
    {
        private string name;
        private string avatar;

        public Player()
        {
            Avatar = "0";
        }

        public string Name
        {
            get => name;
            set
            {
                if (name == value) return;
                name = value;
                NotifyPropertyChanged("Name");
            }
        }
        public string Avatar
        {
            get => avatar;
            set
            {
                if (avatar == value) return;
                avatar = value;
                NotifyPropertyChanged("Avatar");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void NotifyPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
