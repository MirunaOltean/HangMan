using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace HangMan.Models
{
    [Serializable]
    public class ObjectToSerialize
    {

        public ObjectToSerialize()
        {
            ListOfGames = new ObservableCollection<Game>();
        }

        [XmlArray]
        public ObservableCollection<Game> ListOfGames { get; set; }
    }
}
