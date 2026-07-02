using FerienPlausch.Services;

namespace FerienPlausch.Pages;

public partial class JsonViewPage : ContentPage
{
    private readonly RatingService _ratingService = new();

    public JsonViewPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        string json = await _ratingService.GetRawJsonAsync();
        JsonLabel.Text = json;
    }
}