using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace FixMauiApp.Models
{
    public class Term
    {
        public string TermTitle { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool StartDateNotification { get; set; } = false;
        public bool EndDateNotification { get; set; } = false;


        public ObservableCollection<Course> Courses { get; set; } = new ObservableCollection<Course>();

    }
}
