namespace NavigationTesting;

public partial class Page1 : ContentPage
{
	public Page1()
	{
		InitializeComponent();
	}
	private async void OnPage2Clicked(object? sender, EventArgs e)
	{
		await NavigationHelper.GoToPage2();
	}
	private async void OnMainPageClicked(object? sender, EventArgs e)
	{
		await NavigationHelper.GoToMainPage();
	}
}