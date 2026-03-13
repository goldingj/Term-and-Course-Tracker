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

	private async void DeleteTermBtn_Clicked(object sender, EventArgs e)
	{
		var term = BindingContext as Term;

        var confirm = await DisplayAlert("Confirm Delete", "Are you sure you want to delete this term?", "Yes", "No");
		if (!confirm)
		{
			return;
		}

		Logic.MainList.Terms.Remove(term);
		await Navigation.PopAsync();
    }
}