using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FixMauiApp.Models
{
    public class Assessment
    {
        public string AssessmentTitle { get; set; }
        public string AssessmentType { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime EndDate { get; set; } = DateTime.Today;
        public bool StartDateNotification { get; set; } = false;
        public bool EndDateNotification { get; set; } = false;


    }
}
