using FixMauiApp.Models;

namespace FixMauiApp;

public partial class EditCoursePage : ContentPage
{
	public Course CurrentCourse;
	public EditCoursePage(Course course)
	{
		InitializeComponent();
		CurrentCourse = course;
		BindingContext = CurrentCourse;

		if (CurrentCourse.Assessments.Count == 0)
		{
			course.Assessments.Add(new Assessment
			{
				AssessmentType= "Objective"
            });

			course.Assessments.Add(new Assessment
			{
				AssessmentType = "Performance"
			});
        }
    }

	private async void SaveCourseBtn_Clicked(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(CurrentCourse.CourseTitle))
		{
			await DisplayAlert("Error", "Please enter a course title.", "OK");
			return;
		}
		if (CurrentCourse.EndDate < CurrentCourse.StartDate)
		{
			await DisplayAlert("Error", "End date cannot be before the start date.", "OK");
			return;
		}

		foreach (var assessment in CurrentCourse.Assessments)
		{
			if (assessment.StartDate < CurrentCourse.StartDate || assessment.EndDate > CurrentCourse.EndDate)
			{
				await DisplayAlert("Error", $"Assessment '{assessment.AssessmentTitle}' dates must be within the course dates.", "OK");
				return;
            }

			if (assessment.EndDate < assessment.StartDate)
			{
				await DisplayAlert("Error", $"Assessment '{assessment.AssessmentTitle}' end date cannot be before its start date.", "OK");
				return;
            }
        }
            await Navigation.PopAsync();
    }

	private async void DeleteAssessmentBtn_Clicked(object sender, EventArgs e)
	{
		var button = sender as Button;
		var assessment = button.BindingContext as Assessment;

        bool confirm = await DisplayAlert("Confirm Delete", "Are you sure you want to delete this course?", "Yes", "No");
		
		if (!confirm)
		{
			return;
		}

		CurrentCourse.Assessments.Remove(assessment);

    }
}