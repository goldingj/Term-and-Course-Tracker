namespace FixMauiApp;
using FixMauiApp.Models;
using FixMauiApp.Logic;


public partial class AddTermPage : ContentPage
{
	public AddTermPage()
	{
		InitializeComponent();
	}

	private async void SaveButton_Clicked(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(TermTitleEntry.Text))
		{
			await DisplayAlert("Error", "Please enter a term title.", "OK");
			return;
        }

		if (EndDatePicker.Date < StartDatePicker.Date) 
		{
			await DisplayAlert("Error", "End date can not be before the start date.", "OK");
			return;
		}
		
        var newTerm = new Term
		{
			TermTitle = TermTitleEntry.Text,
			StartDate = StartDatePicker.Date,
			EndDate = EndDatePicker.Date
        };

		if(!string.IsNullOrWhiteSpace(CourseOneEntry.Text))
			newTerm.Courses.Add(new Course {CourseTitle = CourseOneEntry.Text });

        if (!string.IsNullOrWhiteSpace(CourseTwoEntry.Text))
            newTerm.Courses.Add(new Course { CourseTitle = CourseTwoEntry.Text });

        if (!string.IsNullOrWhiteSpace(CourseThreeEntry.Text))
            newTerm.Courses.Add(new Course { CourseTitle = CourseThreeEntry.Text });

        if (!string.IsNullOrWhiteSpace(CourseFourEntry.Text))
            newTerm.Courses.Add(new Course { CourseTitle = CourseFourEntry.Text });

        if (!string.IsNullOrWhiteSpace(CourseFiveEntry.Text))
            newTerm.Courses.Add(new Course { CourseTitle = CourseFiveEntry.Text });

        if (!string.IsNullOrWhiteSpace(CourseSixEntry.Text))
            newTerm.Courses.Add(new Course { CourseTitle = CourseSixEntry.Text });

        MainList.AddTerm(newTerm);
    }
}