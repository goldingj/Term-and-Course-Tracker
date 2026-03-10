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
}