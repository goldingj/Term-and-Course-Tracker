using FixMauiApp.Models;
using System.Net.Mail;
using Plugin.LocalNotification;
using SQLite;
using FixMauiApp.Logic;
using FixMauiApp.Services;

namespace FixMauiApp;

public partial class EditCoursePage : ContentPage
{
	public Course CurrentCourse;
	public EditCoursePage(Course course)
	{
		InitializeComponent();
		CurrentCourse = course;
		BindingContext = CurrentCourse;
        
    }

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		CurrentCourse.Assessments= await DataBase.GetAssessments(CurrentCourse.CourseID);
		AssessmentsCollection.ItemsSource = CurrentCourse.Assessments;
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
			return;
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

			var assessments = await DataBase.GetAssessments(course.CourseID);

		

        foreach (var assessment in assessments)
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

		

		await DataBase.UpdateCourse(course);

       
        foreach (var assessment in assessments)
        {
            await DataBase.UpdateAssessment(assessment);
           
        }

        if (course.StartDateNotification && CurrentCourse.StartDate > DateTime.Now)
		{
			await App.NotificationManager.ShowNotification("Course Starting Soon", $"{course.CourseTitle} starts on {course.StartDate:d}.", CurrentCourse.StartDate, course.CourseID * 1000 + 1);
			
        }

		if (course.EndDateNotification && CurrentCourse.EndDate > DateTime.Now)
		{
			await App.NotificationManager.ShowNotification("Course Ending Soon", $"{course.CourseTitle} ends on {course.EndDate:d}.", CurrentCourse.EndDate, course.CourseID * 1000 + 2);
        }

        

        foreach (var assessment in assessments)
		{
			if (assessment.StartDateNotification && assessment.StartDate > DateTime.Now)
			{
				await App.NotificationManager.ShowNotification("Assessment Starting Soon", $"{assessment.AssessmentTitle} starts on {assessment.StartDate:d}.", assessment.StartDate, assessment.AssessmentID * 2000 + 101);
            }

			if (assessment.EndDateNotification && assessment.EndDate > DateTime.Now)
			{
				await App.NotificationManager.ShowNotification("Assessment Ending Soon", $"{assessment.AssessmentTitle} ends on {assessment.EndDate:d}.", assessment.EndDate, assessment.AssessmentID * 2000 + 102);
            }
        }
		
        await Navigation.PopAsync();
    }

	private async void DeleteObjAssessmentBtn_Clicked(object sender, EventArgs e)
	{
		var assessments = (await DataBase.GetAssessments(CurrentCourse.CourseID)).FirstOrDefault(a => a.AssessmentType == "Objective");

		if (assessments == null)
		{
			return;
		}

		bool confirm = await DisplayAlert("Confirm Delete", "Are you sure you want to delete the objective assessment?", "Yes", "No");

		if (!confirm)
		{ 
			return; 
		}

		await DataBase.DeleteAssessment(assessments);
		AssessmentsCollection.ItemsSource = await DataBase.GetAssessments(CurrentCourse.CourseID);

    }

    private async void DeletePerfAssessmentBtn_Clicked(object sender, EventArgs e)
    {
        var assessments = (await DataBase.GetAssessments(CurrentCourse.CourseID)).FirstOrDefault(a => a.AssessmentType == "Performance");

        if (assessments == null)
        {
            return;
        }

        bool confirm = await DisplayAlert("Confirm Delete", "Are you sure you want to delete the performance assessment?", "Yes", "No");

        if (!confirm)
        {
            return;
        }

        await DataBase.DeleteAssessment(assessments);
        AssessmentsCollection.ItemsSource = await DataBase.GetAssessments(CurrentCourse.CourseID);

    }

    private async void AddObjAssessmentBtn_Clicked(object sender, EventArgs e)
	{
		var assessments = await DataBase.GetAssessments(CurrentCourse.CourseID);

        if (assessments.Any(a=>a.AssessmentType == "Objective"))
		{
			await DisplayAlert("Error", "There is already an objective assessment for this course", "OK");
			return;
        }

        var newObjAssessment = new Assessment
		{
			CourseId = CurrentCourse.CourseID,
            AssessmentType = "Objective",
			StartDate = DateTime.Today,
			EndDate = DateTime.Today
		};

		await DataBase.AddAssessment(newObjAssessment);
		AssessmentsCollection.ItemsSource = await DataBase.GetAssessments(CurrentCourse.CourseID);
    }

	private async void AddPerfAssessmentBtn_Clicked(object sender, EventArgs e)
	{
		var assessments = await DataBase.GetAssessments(CurrentCourse.CourseID);

        if (assessments.Any(a => a.AssessmentType == "Performance"))
        {
            await DisplayAlert("Error", "There is already a performance assessment for this course", "OK");
            return;
        }

        var newPerfAssessment = new Assessment
		{
			CourseId = CurrentCourse.CourseID,
            AssessmentType = "Performance",
			StartDate = DateTime.Today,
			EndDate = DateTime.Today
		};

		await DataBase.AddAssessment(newPerfAssessment);
		AssessmentsCollection.ItemsSource = await DataBase.GetAssessments(CurrentCourse.CourseID);
    }

	private async Task ShowNotification(string title, string message, DateTime date, int id)
	{
		var request = new NotificationRequest
		{
			NotificationId = id,
            Title = title,
			Description = message,
			Schedule = new NotificationRequestSchedule
			{
				NotifyTime = date
			}
		};
		await LocalNotificationCenter.Current.Show(request);
    }
}