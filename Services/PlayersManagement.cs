using HangMan.Models;
using System;
using System.Collections.ObjectModel;
using System.IO;

namespace HangMan.Services
{
    public class PlayersManagement
    {
        private readonly ObservableCollection<Player> players;
        private ObjectToSerialize Obj { get; set; }

        public PlayersManagement(ObservableCollection<Player> players)
        {
            this.players = players;
        }
        public void NewPlayer(Player player)
        {
            players.Add(player);

            if (!Directory.Exists(".\\Players\\" + player.Name))
            {
                _ = Directory.CreateDirectory(".\\Players\\" + player.Name);

                // Create the file.
                using (StreamWriter fs = File.CreateText(".\\Players\\" + player.Name + "\\Info.txt"))
                {
                    fs.WriteLine(player.Name);
                    fs.WriteLine(player.Avatar);
                }

                string[] categories = new string[] { "All Categories", "Movies", "Countries", "Cities", "Colors", "Subjects", "Languages" };

                // Create the statistics file.
                using (StreamWriter fs = File.CreateText(".\\Players\\" + player.Name + "\\Statistics.txt"))
                {
                    for(int i = 0; i < categories.Length; i++)
                    {
                        fs.WriteLine(categories[i]);
                        fs.WriteLine("0");
                        fs.WriteLine("0");
                    }            
                }

                SerializationActions actions = new SerializationActions(player);
                Obj = new ObjectToSerialize {};
                actions.SerializeObject(Obj);
            }
        }

        public void RemovePlayer(Player player)
        {
            _ = players.Remove(player);
            Directory.Delete(".\\Players\\" + player.Name,true);
        }
    }
}
