namespace HelloWorld;

public partial class AndereSeite : ContentPage
{
	public AndereSeite()
	{
		InitializeComponent();
	}
	
	private async void OnWeitereSeiteClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(WeitereSeite));
	}
	private async void OnZuruckZurMainPageClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//MainPage");
	}
	private async void OnZuruckImStackClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("..");
	}
    public static async Task GoToWeitereSeite()
    {
        await Shell.Current.GoToAsync("//WeitereSeite");
    }
}