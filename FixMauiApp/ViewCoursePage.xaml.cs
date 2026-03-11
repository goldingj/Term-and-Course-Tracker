using FixMauiApp.Models;
using Microsoft.Maui.ApplicationModel.Communication;

namespace FixMauiApp;

public partial class ViewCoursePage : ContentPage
{
	public ViewCoursePage(Course course)
	{
		InitializeComponent();
		BindingContext = course;
	}

	private async void ShareNotesBtn_Clicked(object sender, EventArgs e)
	{
		var course = BindingContext as Course;

		if (course == null || string.IsNullOrWhiteSpace(course.Notes))
		{
			await DisplayAlert("No Notes", "There are no notes to share for this course.", "OK");
			return;
		}

		try
		{
			var message = new EmailMessage
			{
				Subject = $"Notes for {course.CourseTitle}",
				Body = course.Notes
			};

			await Email.Default.ComposeAsync(message);
		}
		catch (FeatureNotSupportedException)
		{
			await DisplayAlert("Error", "Email sharing is not supported on this device.", "OK");
		}
	}
}