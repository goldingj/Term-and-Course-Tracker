namespace FixMauiApp;
using FixMauiApp.Models;

public partial class EditTermPage : ContentPage
{
	private Term _term;
    public EditTermPage(Term term)
	{
		InitializeComponent();
		_term = term;

		BindingContext = _term;
    }

	private async void SaveChangesBtn_Clicked(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(_term.TermTitle))
		{
			await DisplayAlert("Error", "Please enter a term title.", "OK");

			return;
        }

        if(_term.EndDate < _term.StartDate)

        {
            await DisplayAlert("Error", "End date can not be before the start date.", "OK");

            return;
        }

		await Navigation.PopAsync();
    }

	private async void EditCourseBtn_Clicked(object sender, EventArgs e)
	{
		var button = sender as Button;
		var course = button?.BindingContext as Course;


        await Navigation.PushAsync(new EditCoursePage(course));
    }

	private async void DeleteCourseBtn_Clicked(object sender, EventArgs e)
	{
		var button = sender as Button;
		var course = button?.BindingContext as Course;
		var term = BindingContext as Term;

        var confirm = await DisplayAlert("Confirm Delete", $"Are you sure you want to delete the course '{course?.CourseTitle}'?", "Yes", "No");

		if (!confirm)
		{
			return;
		}

		term.Courses.Remove(course);
    }

	private async void AddCourseBtn_Clicked(object sender, EventArgs e)
	{
		var term = BindingContext as Term;

		if(term.Courses.Count >= 6)
		{
			await DisplayAlert("Error", "A term can not have more than 6 courses.", "OK");
			return;
        }

        var newCourse = new Course
		{
			CourseTitle = "",
			StartDate = DateTime.Now,
			EndDate = DateTime.Now,
			Status = "Planned"
		};

		term.Courses.Add(newCourse);
		await Navigation.PushAsync(new EditCoursePage(newCourse));
    }
}