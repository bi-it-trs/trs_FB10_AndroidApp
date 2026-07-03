using System.Text.Json;

namespace RatingTest;

public partial class MainPage : ContentPage
{
    private readonly string ratingsFilePath;

    public MainPage()
    {
        InitializeComponent();

        ratingsFilePath = Path.Combine(FileSystem.Current.AppDataDirectory, "ratings.json");

        RatingPicker.ItemsSource = new List<int> { 1, 2, 3, 4, 5 };
        RatingPicker.SelectedIndex = 4;
    }
    public class RatingEntry
    {
        public string CourseName { get; set; } = "";
        public int Stars { get; set; }
        public string Comment { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
    private async void OnSaveRatingClicked(object sender, EventArgs e)
    {
        string courseName = CourseNameEntry.Text?.Trim() ?? "";
        string comment = CommentEditor.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(courseName))
        {
            await DisplayAlertAsync("Fehler", "Bitte Kursname eingeben.", "OK");
            return;
        }

        if (RatingPicker.SelectedItem == null)
        {
            await DisplayAlertAsync("Fehler", "Bitte Rating auswählen.", "OK");
            return;
        }

        int stars = (int)RatingPicker.SelectedItem;

        RatingEntry newRating = new RatingEntry
        {
            CourseName = courseName,
            Stars = stars,
            Comment = comment,
            CreatedAt = DateTime.Now
        };

        List<RatingEntry> ratings = await LoadRatingsAsync();

        ratings.Add(newRating);

        await SaveRatingsAsync(ratings);

        StatusLabel.Text = $"Gespeichert: {courseName} mit {stars} Sternen.";

        CourseNameEntry.Text = "";
        CommentEditor.Text = "";
        RatingPicker.SelectedIndex = 4;
    }

    private async Task<List<RatingEntry>> LoadRatingsAsync()
    {
        if (!File.Exists(ratingsFilePath))
        {
            return new List<RatingEntry>();
        }

        string json = await File.ReadAllTextAsync(ratingsFilePath);

        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<RatingEntry>();
        }

        List<RatingEntry>? ratings = JsonSerializer.Deserialize<List<RatingEntry>>(json);

        return ratings ?? new List<RatingEntry>();
    }

    private async Task SaveRatingsAsync(List<RatingEntry> ratings)
    {
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(ratings, options);

        await File.WriteAllTextAsync(ratingsFilePath, json);
    }

    private async void OnShowFilePathClicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("JSON-Datei", ratingsFilePath, "OK");
    }
}

