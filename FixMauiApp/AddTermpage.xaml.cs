namespace FixMauiApp;
using FixMauiApp.Models;
using FixMauiApp.Logic;


public partial class AddTermPage : ContentPage
{
	public AddTermPage()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		TermTitleEntry.Text = string.Empty;
		StartDatePicker.Date = DateTime.Today;
		EndDatePicker.Date = DateTime.Today;
		CourseOneEntry.Text = string.Empty;
		CourseTwoEntry.Text = string.Empty;
		CourseThreeEntry.Text = string.Empty;
		CourseFourEntry.Text = string.Empty;
		CourseFiveEntry.Text = string.Empty;
		CourseSixEntry.Text = string.Empty;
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

		await DataBase.AddTerm(newTerm);

		if (!string.IsNullOrWhiteSpace(CourseOneEntry.Text))
		{
			var course = new Course
			{
				TermId = newTerm.TermID,

				CourseTitle = CourseOneEntry.Text,
			};

			await DataBase.AddCourse(course);
		}

        if (!string.IsNullOrWhiteSpace(CourseTwoEntry.Text))
        {
            var course = new Course
            {
                TermId = newTerm.TermID,

                CourseTitle = CourseTwoEntry.Text,
            };

            await DataBase.AddCourse(course);
        }

        if (!string.IsNullOrWhiteSpace(CourseThreeEntry.Text))
        {
            var course = new Course
            {
                TermId = newTerm.TermID,

                CourseTitle = CourseThreeEntry.Text,
            };

            await DataBase.AddCourse(course);
        }

        if (!string.IsNullOrWhiteSpace(CourseFourEntry.Text))
        {
            var course = new Course
            {
                TermId = newTerm.TermID,

                CourseTitle = CourseFourEntry.Text,
            };

            await DataBase.AddCourse(course);
        }

        if (!string.IsNullOrWhiteSpace(CourseFiveEntry.Text))
        {
            var course = new Course
            {
                TermId = newTerm.TermID,

                CourseTitle = CourseFiveEntry.Text,
            };

            await DataBase.AddCourse(course);
        }

        if (!string.IsNullOrWhiteSpace(CourseSixEntry.Text))
        {
            var course = new Course
            {
                TermId = newTerm.TermID,

                CourseTitle = CourseSixEntry.Text,
            };

            await DataBase.AddCourse(course);
        }
    }
}