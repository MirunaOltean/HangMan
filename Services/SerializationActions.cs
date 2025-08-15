using HangMan.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace HangMan.Services
{
    public class SerializationActions
    {
        public ObservableCollection<Game> ListOfGames;
        Player currentPlayer;
        public SerializationActions(Player player)
        {
            currentPlayer = player ;
            ListOfGames = new ObservableCollection<Game>();
        }
        public void SerializeObject(ObjectToSerialize entity)
        {
            XmlSerializer xmlser = new XmlSerializer(typeof(ObjectToSerialize));
            FileStream fileStr = new FileStream("Players\\" + currentPlayer.Name + "\\Games.xml", FileMode.Create);
            xmlser.Serialize(fileStr, entity);
            fileStr.Dispose();
        }

        public ObservableCollection<Game> DeserializeObject()
        {
            XmlSerializer xmlser = new XmlSerializer(typeof(ObjectToSerialize));
            FileStream file = new FileStream("Players\\" + currentPlayer.Name + "\\Games.xml", FileMode.Open);
            //se pierde referinta la colectie prin reinitializarea ei cu un alt obiect
            //this.cars = (xmlser.Deserialize(file) as ObjectToSerialize).Cars;
            //din acest motiv repopulez colectia this.cars cu elementele colectiei obtinute prin deserializare
            ObservableCollection<Game> c = (xmlser.Deserialize(file) as ObjectToSerialize).ListOfGames;
            ListOfGames.Clear();
            foreach (Game game in c)
            {
                ListOfGames.Add(game);
            }
            file.Dispose();
            return ListOfGames;
        }
    }
}
