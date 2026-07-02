using FerienPlausch.Models;
using FerienPlausch.Services;

namespace FerienPlausch.Pages;

public partial class ActivityDetailPage : ContentPage, IQueryAttributable
{
    private HolidayActivity? _activity;
    private readonly RatingService _ratingService = new();
    private int _selectedStars;

    public ActivityDetailPage()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("activity", out object? value) && value is HolidayActivity activity)
        {
            _activity = activity;

            TitleLabel.Text = activity.Title;
            LocationLabel.Text = $"Ort: {activity.Location}";
            CategoryLabel.Text = $"Kategorie: {activity.Category}";
            AgeLabel.Text = $"Alter: {activity.MinAge} - {activity.MaxAge}";
            DescriptionLabel.Text = activity.Description;
        }
    }

    private void OnStarClicked(object sender, EventArgs e)
    {
        if (sender is not Button button)
            return;

        if (int.TryParse(button.CommandParameter?.ToString(), out int stars))
        {
            _selectedStars = stars;
            SelectedStarsLabel.Text = $"Ausgewählt: {_selectedStars} Stern{(_selectedStars == 1 ? string.Empty : "e")}";
        }
    }

    private async void OnSaveRatingClicked(object sender, EventArgs e)
    {
        if (_activity is null)
        {
            await DisplayAlertAsync("Hinweis", "Keine Aktivität ausgewählt.", "OK");
            return;
        }

        if (_selectedStars < 1)
        {
            await DisplayAlertAsync("Hinweis", "Bitte zuerst Sterne auswählen.", "OK");
            return;
        }

        await _ratingService.SaveRatingAsync(new ActivityRating
        {
            ActivityId = _activity.Id,
            Stars = _selectedStars,
            Comment = CommentEditor.Text,
            CreatedAt = DateTime.UtcNow
        });

        await DisplayAlertAsync("Erfolg", "Bewertung gespeichert.", "OK");
    }
}