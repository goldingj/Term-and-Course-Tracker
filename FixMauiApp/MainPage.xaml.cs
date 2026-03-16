using FixMauiApp.Logic;
using FixMauiApp.Models;
using System.Threading.Tasks;

namespace FixMauiApp
{
    public partial class MainPage : ContentPage
    {
        Term CurrentTerm { get; set; }

        public MainPage()
        {
            InitializeComponent();
            LoadCurrentTerm();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadCurrentTerm();
        }

        private async Task LoadCurrentTerm()
        {
            var today = DateTime.Today;
            var terms = await DataBase.GetTerms();
            CurrentTerm = terms.FirstOrDefault(t => t.StartDate <= today && t.EndDate >= today);

            if (CurrentTerm == null)
            {
                NoTermMessage.IsVisible = true;
            }
            else
            {
                NoTermMessage.IsVisible = false;
                CurrentTermLayout.IsVisible = true;

                TermTitleLabel.Text = CurrentTerm.TermTitle;
                StartDateLabel.Text = CurrentTerm.StartDate.ToString("MMMM dd, yyyy");
                EndDateLabel.Text = CurrentTerm.EndDate.ToString("MMMM dd, yyyy");

                var courses = await DataBase.GetCourses(CurrentTerm.TermID);
                CoursesCollectionView.ItemsSource = courses;
            }

            

        }


        private async void ViewCourseBtn_Clicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var course = button.BindingContext as Course;

            await Navigation.PushAsync(new ViewCoursePage(course));

        }

        private async void EditCourseBtn_Clicked(object sender, EventArgs e)
        {

            var button = sender as Button;
            var course = button.BindingContext as Course;

            await Navigation.PushAsync(new EditCoursePage(course));
        }
    }
}
