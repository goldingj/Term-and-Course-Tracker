namespace FixMauiApp;
using FixMauiApp.Logic;
using FixMauiApp.Models;

public partial class AllTermsPage : ContentPage
{
	public AllTermsPage()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		AllTermsCollectionView.ItemsSource = null;
		AllTermsCollectionView.ItemsSource = MainList.Terms;

        if (MainList.Terms.Count == 0)
		{
			NoTermsMessage.IsVisible = true;
			AllTermsCollectionView.IsVisible = false;
		}
		else
		{
			NoTermsMessage.IsVisible = false;
			AllTermsCollectionView.IsVisible = true;
		}
	}

	private async void TermViewBtn_Clicked(object sender, EventArgs e)
	{
		var button = sender as Button;
		var ChosenTerm = button?.CommandParameter as Term;

		if (ChosenTerm != null)
		{
			await Navigation.PushAsync(new ViewTermPage(ChosenTerm));
        }
    }

	private async void EditTermBtn_Clicked(object sender, EventArgs e)
	{
		var button = sender as Button;
		var ChosenTerm = button?.CommandParameter as Term;

		if (ChosenTerm != null)
		{
			await Navigation.PushAsync(new EditTermPage(ChosenTerm));
		}
	}
}