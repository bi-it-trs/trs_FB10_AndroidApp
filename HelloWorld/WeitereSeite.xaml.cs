namespace HelloWorld;

public partial class WeitereSeite : ContentPage
{
	public WeitereSeite()
	{
		InitializeComponent();
	}
    private async void OnZuruckZurMainPageClicked(object? sender, EventArgs e)
    {
		await Shell.Current.GoToAsync("//MainPage");
    }
	private async void OnAndereSeiteClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(AndereSeite));
	}
	private async void OnZuruckImStackClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("..");
	}
}