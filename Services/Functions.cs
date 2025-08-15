using HangMan.Models;
using HangMan.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;

namespace HangMan.Services
{
    public class Functions
    {
        private readonly List<string> Avatars;
        private readonly List<string> Mistakes;
        private int count, nrMistakes;
        private List<Tuple<string, int, int>> Statistics;
        private GameWindowVM myGameWindow;
        private TimerFunctions timer;
        public Functions()
        {
            Avatars = new List<string>();
            Mistakes = new List<string>();
            count = 0;
            nrMistakes = 0;

            string[] A = Directory.GetFiles(@"..\..\Photos\Avatars\");
            for (int i = 0; i < A.Length; i++)
            {
                Avatars.Add(A[i]);
            }

            string[] B = Directory.GetFiles(@"..\..\Photos\Hangman\");
            for (int i = 0; i < B.Length; i++)
            {
                Mistakes.Add(B[i]);
            }
        }

        internal void SetGame(GameWindowVM gameWindowVM)
        {
            myGameWindow = gameWindowVM;
        }

        internal void SetTimer(TimerFunctions timer)
        {
            this.timer = timer;
        }


        internal ObservableCollection<Tuple<string, List<Category>>> GetStatistics()
        {
            ObservableCollection<Tuple<string, List<Category>>> list = new ObservableCollection<Tuple<string, List<Category>>>();
            string[] A = Directory.GetDirectories(".\\Players\\");
            for (int i = 0; i < A.Length; i++)
            {
                if (Directory.Exists(A[i]))
                {
                    StreamReader Textfile = new StreamReader(A[i] + "\\Statistics.txt");

                    List<Category> oneCategory = new List<Category>();
                    for (int j = 0; j < 7; j++)
                    {
                        Category category = new Category()
                        {
                            CategoryName = Textfile.ReadLine(),
                            Wins = Textfile.ReadLine(),
                            Looses = Textfile.ReadLine()
                        };
                        oneCategory.Add(category);
                    }
                    list.Add(new Tuple<string,List<Category>>(A[i].Split('\\').Last(), oneCategory));
                }
            }
            return list;
        }

        internal string ChangeAvatar(string direction)
        {
            if (direction == "right")
            {
                count++;
                if (count < Avatars.Count)
                {
                    return Avatars[count];
                }
                else
                {
                    count = 0;
                    return Avatars[count];
                }
            }
            else if (direction == "left")
            {
                count--;
                if (count >= 0)
                {
                    return Avatars[count];
                }
                else
                {
                    count = Avatars.Count - 1;
                    return Avatars[count];
                }
            }
            else
            {
                string name = direction.ToString().Split('/').Last().Split('.').First();
                string index = GetAvatarIndex(name);

                return index != "-1" ? Avatars[int.Parse(index)] : throw new IndexOutOfRangeException();
            }
        }

        internal ObservableCollection<Tuple<string, bool>> SetButtons(bool value, List<string> LettersUsed)
        {
            ObservableCollection<Tuple<string, bool>> buttonsUsed = new ObservableCollection<Tuple<string, bool>>();

            for (int i = 1; i < 10; i++)
            {
                buttonsUsed.Add(new Tuple<string, bool>(i.ToString(), value));
            }
            buttonsUsed.Add(new Tuple<string, bool>("0", value));

            for (int i = 97; i <= 122; i++)
            {
                char letter = (char)i;
                buttonsUsed.Add(new Tuple<string, bool>(letter.ToString(), value));
            }
            buttonsUsed.Add(new Tuple<string, bool>("-", value));
            buttonsUsed.Add(new Tuple<string, bool>(".", value));
            buttonsUsed.Add(new Tuple<string, bool>("_", value));

            if (value)
            {
                for (int i = 0; i < LettersUsed.Count; i++)
                {
                    int index = buttonsUsed.IndexOf(new Tuple<string, bool>(LettersUsed[i], true));
                    buttonsUsed[index] = new Tuple<string, bool>(LettersUsed[i], false);
                }
            }
            return buttonsUsed;
        }

        public string UpdateWord(string txt, string letter, string chosenWord)
        {
            for (int i = 0; i < chosenWord.Length; i++)
            {
                if (chosenWord[i].ToString() == letter)
                {
                    char[] charArr = txt.ToCharArray();
                    charArr[i] = char.Parse(letter);
                    txt = new string(charArr);
                }
                else if (chosenWord[i].ToString() == letter.ToUpper())
                {
                    char[] charArr = txt.ToCharArray();
                    charArr[i] = char.Parse(letter.ToUpper());
                    txt = new string(charArr);
                }
            }
            return txt;
        }
        internal string ChangeMistakesCount(int mistakesCount)
        {
            if (mistakesCount != -1)
            {
                nrMistakes = mistakesCount;
            }
            return nrMistakes < Mistakes.Count ? Mistakes[nrMistakes++] : "null";
        }
        public string GetAvatarIndex(string avatarName)
        {
            for (int i = 0; i < Avatars.Count; i++)
            {
                if (Avatars[i].Contains(avatarName))
                {
                    return i.ToString();
                }
            }
            return "-1";
        }
        internal void ListOfCategories(string file, ref List<string> list)
        {
            if (File.Exists(file))
            {
                StreamReader Textfile = new StreamReader(file);
                string line;
                while ((line = Textfile.ReadLine()) != null)
                {
                    list.Add(line);
                }
            }
        }
        internal string CategoryClicked(string category)
        {
            List<string> listOfCategories = new List<string>();

            if (category != "All Categories")
            {
                ListOfCategories(".\\Categories\\" + category + ".txt", ref listOfCategories);
            }
            else
            {
                string[] A = Directory.GetFiles(".\\Categories\\");
                for (int i = 0; i < A.Length; i++)
                {
                    ListOfCategories(A[i], ref listOfCategories);
                }
            }

            //setting the random word to be guessed from the selected category
            Random rnd = new Random();
            string word = listOfCategories[rnd.Next(0, listOfCategories.Count)];
            if (word[word.Length - 1] == '\t')
                word = word.Split('\t').First();
            return word;
        }
        internal void UpdateStatistics(bool win, string category, string playerName)
        {
            StreamReader Textfile = new StreamReader(".\\Players\\" + playerName + "\\Statistics.txt");
            Statistics = new List<Tuple<string, int, int>>();

            for (int i = 0; i < 7; i++)
            {
                string Category = Textfile.ReadLine();
                int wins = int.Parse(Textfile.ReadLine());
                int looses = int.Parse(Textfile.ReadLine());
                Statistics.Add(new Tuple<string, int, int>(Category, wins, looses));
            }

            Textfile.Close();
            for (int i = 0; i < Statistics.Count; i++)
            {
                if (Statistics[i].Item1 == category)
                {
                    if (win)
                    {
                        Statistics[i] = new Tuple<string, int, int>(category, Statistics[i].Item2 + 1, Statistics[i].Item3);
                    }
                    else
                    {
                        Statistics[i] = new Tuple<string, int, int>(category, Statistics[i].Item2, Statistics[i].Item3 + 1);
                    }
                }
            }

            // Create the file.
            using (StreamWriter fs = File.CreateText(".\\Players\\" + playerName + "\\Statistics.txt"))
            {
                for (int i = 0; i < Statistics.Count; i++)
                {
                    fs.WriteLine(Statistics[i].Item1);
                    fs.WriteLine(Statistics[i].Item2);
                    fs.WriteLine(Statistics[i].Item3);
                }
            }
        }
        internal int GetId(ObservableCollection<Game> listOfGames)
        {
            if (listOfGames.Count > 0)
            {
                int index = listOfGames.Count - 1;
                return listOfGames[index].Id + 1;
            }
            else return 0;
        }
        internal string AddSpaces(string chosenWord)
        {
            string newWord = "";
            for (int i = 0; i < chosenWord.Length; i++)
            {
                if (chosenWord[i] != ' ')
                {
                    newWord += '_';
                }
                else
                {
                    newWord += ' ';
                }
            }
            return newWord;
        }
        internal void Letter(object commandParameter)
        {
            string letter = commandParameter as string;
            myGameWindow.SelectedGame.LettersUsed.Add(letter);
            myGameWindow.Buttons[myGameWindow.Buttons.IndexOf(new Tuple<string, bool>(letter, true))] = new Tuple<string, bool>(letter, false);

            if (!(myGameWindow.SelectedGame.ChosenWord.Contains(letter) || myGameWindow.SelectedGame.ChosenWord.Contains(letter.ToUpper())))
            {
                string path = ChangeMistakesCount(-1);
                if (path != "null")
                {
                    myGameWindow.HangManStatus = path;
                    myGameWindow.MistakesCount = new ObservableCollection<string>();
                    myGameWindow.SelectedGame.NumberOfMistakes++;
                }
                else
                {
                    timer.StopTimer();
                    UpdateStatistics(false, myGameWindow.SelectedGame.WordCategory, myGameWindow.SelectedPlayer.Name);
                    myGameWindow.SelectedGame.Level = 0;
                    if (MessageBox.Show("You lost the game!! Start new one?", "Game Over", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        NewGame("new game");
                    }
                    else
                    {
                        myGameWindow.Buttons = SetButtons(false, new List<string>());
                    }
                }
            }
            else
            {
                myGameWindow.SelectedGame.StateOfTheWord = UpdateWord(myGameWindow.SelectedGame.StateOfTheWord, letter, myGameWindow.SelectedGame.ChosenWord);
                if (myGameWindow.SelectedGame.StateOfTheWord == myGameWindow.SelectedGame.ChosenWord)
                {
                    timer.StopTimer();
                    if (myGameWindow.SelectedGame.Level == 5)
                    {
                        myGameWindow.Obj.ListOfGames.Remove(myGameWindow.SelectedGame);
                        if (MessageBox.Show("You won the game!! Start new one?", "Congrats", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                        {
                            NewGame("next game");
                        }
                        else
                        {
                            myGameWindow.Buttons = SetButtons(false, new List<string>());
                        }
                        UpdateStatistics(true, myGameWindow.SelectedGame.WordCategory, myGameWindow.SelectedPlayer.Name);
                    }
                    else
                    {
                        NewGame("next level");
                    }
                }
            }
        }
        internal void NewGame(object parameter)
        {
            string message = parameter as string;

            if (message == "next level")
            {
                myGameWindow.SelectedGame = new Game()
                {
                    Level = myGameWindow.SelectedGame.Level + 1,
                    WordCategory = myGameWindow.SelectedGame.WordCategory,
                    Id = myGameWindow.SelectedGame.Id,
                    ChosenWord = CategoryClicked(myGameWindow.SelectedGame.WordCategory)
                };
            }
            if (message == "next game")
            {
                //new game with same Id and same category to overwrite the won one
                myGameWindow.SelectedGame = new Game(myGameWindow.SelectedGame.Id, myGameWindow.SelectedGame.WordCategory);
                myGameWindow.SelectedGame.ChosenWord = CategoryClicked(myGameWindow.SelectedGame.WordCategory);
            }
            if (message == "new game" || message == null)
            {
                myGameWindow.SelectedGame = new Game(GetId(myGameWindow.Obj.ListOfGames), myGameWindow.NewCategory);
                myGameWindow.SelectedGame.ChosenWord = CategoryClicked(myGameWindow.SelectedGame.WordCategory);
            }

            myGameWindow.SelectedGame.StateOfTheWord = AddSpaces(myGameWindow.SelectedGame.ChosenWord);
            myGameWindow.MistakesCount = null;
        }

    }
}
