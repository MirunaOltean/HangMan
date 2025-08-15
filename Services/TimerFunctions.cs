using HangMan.Models;
using HangMan.ViewModels;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Threading;

namespace HangMan.Services
{
    public class TimerFunctions
    {
        private readonly DispatcherTimer dispatcherTimer = new DispatcherTimer();
        private int delay;
        private DateTime deadline;
        private GameWindowVM currentGame;
        private readonly Functions functions;

        public TimerFunctions(Functions functions)
        {
            dispatcherTimer.Tick += new EventHandler(DispatcherTimer_Tick);
            this.functions = functions;
        }

        private void DispatcherTimer_Tick(object sender, EventArgs e)
        {
            int secondsRemaining = (deadline - DateTime.Now).Seconds;
            if (secondsRemaining == 0)
            {
                dispatcherTimer.Stop();
                dispatcherTimer.IsEnabled = false;
                delay = 50;
                functions.UpdateStatistics(false, currentGame.SelectedGame.WordCategory, currentGame.SelectedPlayer.Name);
                currentGame.SelectedGame.Level = 0;
                if (MessageBox.Show("You lost the game!! Start new one?", "Time is Over", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    functions.NewGame("new game");
                    currentGame.Buttons = functions.SetButtons(false, new List<string>());
                }
            }
            else
            {
                currentGame.SelectedGame.TimeLeft = secondsRemaining.ToString();
            }

        }

        internal void StartTimer(GameWindowVM window)
        {
            currentGame = window;
            currentGame.Buttons = functions.SetButtons(true, currentGame.SelectedGame.LettersUsed);
            delay = int.Parse(currentGame.SelectedGame.TimeLeft);
            deadline = DateTime.Now.AddSeconds(delay);
            dispatcherTimer.Start();
        }

        internal void StopTimer()
        {
            dispatcherTimer.Stop();
            currentGame.Buttons = functions.SetButtons(false, new List<string>());
            delay = (deadline - DateTime.Now).Seconds;
            deadline = DateTime.Now.AddSeconds(delay);
        }
    }
}
