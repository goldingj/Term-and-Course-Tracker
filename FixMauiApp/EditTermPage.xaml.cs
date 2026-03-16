namespace FixMauiApp;
using SQLite;
using FixMauiApp.Logic;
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

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		CoursesCollection.ItemsSource = await DataBase.GetCourses(_term.TermID);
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

		await DataBase.DeleteCourse(course);
    }

	private async void AddCourseBtn_Clicked(object sender, EventArgs e)
	{
		var term = BindingContext as Term;
		var courses = await DataBase.GetCourses(term.TermID);

        if (courses.Count >= 6)
		{
			await DisplayAlert("Error", "A term can not have more than 6 courses.", "OK");
			return;
        }

        var newCourse = new Course
		{
			TermId = term.TermID,
            CourseTitle = "",
			StartDate = DateTime.Now,
			EndDate = DateTime.Now,
			Status = "Planned"
		};

		await DataBase.AddCourse(newCourse);
        await Navigation.PushAsync(new EditCoursePage(newCourse));
    }

    private async void DeleteTermBtn_Clicked(object sender, EventArgs e)
    {
        var term = BindingContext as Term;

        var confirm = await DisplayAlert("Confirm Delete", "Are you sure you want to delete this term?", "Yes", "No");
        if (!confirm)
        {
            return;
        }

        await DataBase.DeleteTerm(term);
        await Navigation.PopAsync();
    }
}