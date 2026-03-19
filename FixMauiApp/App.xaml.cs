using FixMauiApp.Models;
using FixMauiApp.Logic;
using System.Threading.Tasks;
using Plugin.LocalNotification;
using FixMauiApp.Services;

namespace FixMauiApp
{
    public partial class App : Application
    {
        public static INotificationManager NotificationManager { get; private set; }
        public App()
        {
            InitializeComponent();
            NotificationManager = new NotificationManagerService();
            OnAppStart();
            
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

        private async void OnAppStart()
        {
            await DataBase.InitializeAsync();
            await StartingTermInfo();
        }

        

        private async Task StartingTermInfo()
        {
            var currentTerms = await DataBase.GetTerms();
            if (currentTerms.Count == 0)
            {
                var term = new Term
                {
                    TermTitle = "Sample Term",
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddMonths(6)
                };

                await DataBase.AddTerm(term);

                var course = new Course
                {
                    TermId = term.TermID,
                    CourseTitle = "Mobile Application Development",
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddMonths(3),
                    Status = "In Progress",
                    InstructorName = "Anika Patel",
                    InstructorPhone = "555-123-4567",
                    InstructorEmail = "anika.patel@strimeuniversity.edu"
                };

                await DataBase.AddCourse(course);

                var objAssessment = new Assessment
                {
                    CourseId = course.CourseID,
                    AssessmentTitle = "Sit-Down Assessment",
                    StartDate = DateTime.Now.AddDays(14),
                    EndDate = DateTime.Now.AddDays(21),
                    AssessmentType = "Objective"
                };

                await DataBase.AddAssessment(objAssessment);

                var perfAssessment = new Assessment
                {
                    CourseId = course.CourseID,
                    AssessmentTitle = "Maui Project",
                    StartDate = DateTime.Now.AddDays(30),
                    EndDate = DateTime.Now.AddDays(37),
                    AssessmentType = "Performance"
                };

                await DataBase.AddAssessment(perfAssessment);
            }
        }
    }
}