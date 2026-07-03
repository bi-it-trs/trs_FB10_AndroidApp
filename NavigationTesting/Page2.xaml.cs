namespace NavigationTesting;

public partial class Page2 : ContentPage
{
	public Page2()
	{
		InitializeComponent();
	}
	private async void OnPage1Clicked(object? sender, EventArgs e)
	{
		await NavigationHelper.GoToPage1();
	}
	private async void OnMainPageClicked(object? sender, EventArgs e)
	{
		await NavigationHelper.GoToMainPage();
	}
}