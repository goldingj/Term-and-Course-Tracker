using FixMauiApp.Models;
using FixMauiApp.Logic;

namespace FixMauiApp;

public partial class ViewTermPage : ContentPage
{
	private Term _term;
    public ViewTermPage(Term term)
	{
		InitializeComponent();
		_term = term;

		BindingContext = _term;
    }

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		var courses = await DataBase.GetCourses(_term.TermID);
		CoursesCollection.ItemsSource = courses;
    }

    private async void ViewCourseBtn_Clicked(object sender, EventArgs e)
	{
		var button = sender as Button;
		var course = button?.BindingContext as Course;

        await Navigation.PushAsync(new ViewCoursePage(course));
    }

	
}