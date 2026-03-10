using FixMauiApp.Logic;
using FixMauiApp.Models;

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

        private void LoadCurrentTerm()
        {
            var today = DateTime.Today;

            CurrentTerm = MainList.Terms.FirstOrDefault(t => t.StartDate <= today && t.EndDate >= today);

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

                CoursesCollectionView.ItemsSource = CurrentTerm.Courses;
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
