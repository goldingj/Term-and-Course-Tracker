using FixMauiApp.Models;

namespace FixMauiApp;

public partial class ViewCoursePage : ContentPage
{
	public ViewCoursePage(Course course)
	{
		InitializeComponent();
		BindingContext = course;
    }
}