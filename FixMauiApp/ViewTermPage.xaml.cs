using FixMauiApp.Models;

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

	private async void ViewCourseBtn_Clicked(object sender, EventArgs e)
	{
		var button = sender as Button;
		var course = button?.BindingContext as Course;

        await Navigation.PushAsync(new ViewCoursePage(course));
    }
}