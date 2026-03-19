using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FixMauiApp.Models
{
    public class Assessment
    {
        [PrimaryKey, AutoIncrement]
        public int AssessmentID { get; set; }
        public int CourseId { get; set; }
        public string AssessmentTitle { get; set; }
        public string AssessmentType { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime EndDate { get; set; } = DateTime.Today;
        
        public bool StartDateNotification { get; set; }


        public bool EndDateNotification { get; set; }



    }
}
