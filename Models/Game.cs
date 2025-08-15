using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HangMan.Models
{
    public class Game : INotifyPropertyChanged
    {
        private string stateOfTheWord;
        private string wordCategory;
        private int numberOfMistakes;
        private string timeLeft;
        private List<string> lettersUsed;
        private string chosenWord;
        private int id;
        private int level;
        public Game()
        {
            numberOfMistakes = 0;
            timeLeft = "50";
            lettersUsed = new List<string>();
        }

        public Game(int id, string category)
        {
            this.id = id;
            wordCategory = category;
            stateOfTheWord = "";
            lettersUsed = new List<string>();
            chosenWord = "";
            numberOfMistakes = 0;
            timeLeft = "50";
            Level = 0;
        }

        public int Id
        {
            get => id;
            set
            {
                id = value;
                NotifyPropertyChanged("Id");
            }
        }
        public string TimeLeft
        {
            get => timeLeft;
            set
            {
                if (timeLeft == value) return;
                timeLeft = value;
                NotifyPropertyChanged("TimeLeft");
            }
        }
        public int NumberOfMistakes
        {
            get => numberOfMistakes;
            set
            {
                if (numberOfMistakes == value) return;
                numberOfMistakes = value;
                NotifyPropertyChanged("NumberOfMistakes");
            }
        }
        public string WordCategory
        {
            get
            {
                return wordCategory == "AllCategories" ? "All Categories" : wordCategory;
            }
            set
            {
                if (wordCategory == value) return;
                wordCategory = value;
                NotifyPropertyChanged("WordCategory");
            }
        }
        public string StateOfTheWord
        {
            get => stateOfTheWord;
            set
            {
                if (stateOfTheWord == value) return;
                stateOfTheWord = value;
                NotifyPropertyChanged("StateOfTheWord");
            }
        }
        public string ChosenWord
        {
            get => chosenWord;
            set
            {
                if (chosenWord == value) return;
                chosenWord = value;
                NotifyPropertyChanged("ChosenWord");
            }
        }
        public List<string> LettersUsed
        {
            get => lettersUsed;
            set
            {
                if (lettersUsed == value) return;
                lettersUsed = value;
                NotifyPropertyChanged("LettersUsed");
            }
        }

        public int Level
        {
            get => level;
            set
            {
                level = value;
                NotifyPropertyChanged("Level");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void NotifyPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
