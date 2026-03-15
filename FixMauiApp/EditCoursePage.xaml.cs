using FixMauiApp.Models;
using System.Net.Mail;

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

	private bool IsValidEmail(string email)
	{
		try
		{
			var addr = new MailAddress(email);
			return addr.Address == email;
		}
		catch
		{
			return false;
		}
    }

    private async void SaveCourseBtn_Clicked(object sender, EventArgs e)
	{
		var course = BindingContext as Course;

        if (string.IsNullOrWhiteSpace(course.CourseTitle) ||
			string.IsNullOrWhiteSpace(course.Status) ||
            string.IsNullOrWhiteSpace(course.InstructorName) ||
			string.IsNullOrWhiteSpace(course.InstructorPhone) ||
			string.IsNullOrWhiteSpace(course.InstructorEmail))
        {
			await DisplayAlert("Error", "Please fill in all required fields.", "OK");

        }

		if (!IsValidEmail(course.InstructorEmail))
		{
			await DisplayAlert("Error", "Please enter a valid email address.", "OK");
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

	private async void AddObjAssessmentBtn_Clicked(object sender, EventArgs e)
	{
		if(CurrentCourse.Assessments.Any(a=>a.AssessmentType == "Objective"))
		{
			await DisplayAlert("Error", "There is already an objective assessment for this course", "OK");
			return;
        }

        CurrentCourse.Assessments.Add(new Assessment
		{
			AssessmentType = "Objective",
			StartDate = DateTime.Today,
			EndDate = DateTime.Today
		});
    }

	private async void AddPerfAssessmentBtn_Clicked(object sender, EventArgs e)
	{
        if (CurrentCourse.Assessments.Any(a => a.AssessmentType == "Performance"))
        {
            await DisplayAlert("Error", "There is already a performance assessment for this course", "OK");
            return;
        }

        CurrentCourse.Assessments.Add(new Assessment
		{
			AssessmentType = "Performance",
			StartDate = DateTime.Today,
			EndDate = DateTime.Today
		});
    }
}