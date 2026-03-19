using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using SQLite;

namespace FixMauiApp.Models
{
    public class Course
    {
        [PrimaryKey, AutoIncrement]
        public int CourseID { get; set; }
        public int TermId { get; set; }
        public string CourseTitle { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime EndDate { get; set; }  = DateTime.Today;
        public string Status { get; set; }
        public string InstructorName { get; set; }
        public string InstructorPhone { get; set; }
        public string InstructorEmail { get; set; }
        public string Notes { get; set; }

        public bool StartDateNotification { get; set; }= false;
        public bool EndDateNotification { get; set; }= false;

        [Ignore]
        public List<Assessment> Assessments { get; set; } = new List<Assessment>();



    }
}
