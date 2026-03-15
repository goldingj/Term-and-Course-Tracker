using FixMauiApp.Models;
using FixMauiApp.Logic;

namespace FixMauiApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            StartingTermInfo();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

        private void StartingTermInfo()
        {
            if (MainList.Terms.Count == 0)
            {
                var term = new Term
                {
                    TermTitle = "Sample Term",
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddMonths(6)
                };

                term.Courses.Add(new Course
                {
                    CourseTitle = "Mobile Application Development - C#",
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddMonths(3),
                    Status = "In Progress",
                    InstructorName = "Anika Patel",
                    InstructorPhone = "555-123-4567",
                    InstructorEmail = "anika.patel@strimeuniversity.edu"
                });

                var objAssessment = new Assessment
                {
                    AssessmentTitle = "Sit-Down Assessment",
                    StartDate = DateTime.Now.AddDays(14),
                    EndDate = DateTime.Now.AddDays(21),
                    AssessmentType = "Objective"
                };

                var perfAssessment = new Assessment
                {
                    AssessmentTitle = "Maui Project",
                    StartDate = DateTime.Now.AddDays(30),
                    EndDate = DateTime.Now.AddDays(37),
                    AssessmentType = "Performance"
                };

                term.Courses[0].Assessments.Add(objAssessment);
                term.Courses[0].Assessments.Add(perfAssessment);


                MainList.Terms.Add(term);
            }
        }
    }
}