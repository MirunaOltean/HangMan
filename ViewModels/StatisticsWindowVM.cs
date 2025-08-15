using HangMan.Models;
using HangMan.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HangMan.ViewModels
{
    public class StatisticsWindowVM
    {
        private readonly Functions functions;

        public StatisticsWindowVM()
        {
            functions = new Functions();
            Categories = functions.GetStatistics();
        }
        public ObservableCollection<Tuple<string,List<Category>>> Categories { get; set; }

    }
}
