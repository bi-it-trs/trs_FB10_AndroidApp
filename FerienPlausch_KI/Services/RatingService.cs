using System.Text.Json;
using FerienPlausch.Models;

namespace FerienPlausch.Services;

public class RatingService
{
    private readonly string _filePath;

    public RatingService()
    {
        _filePath = Path.Combine(FileSystem.AppDataDirectory, "ratings.json");
    }
    public async Task<string> GetRawJsonAsync()
    {
        if (!File.Exists(_filePath))
            return "[]";
        return await File.ReadAllTextAsync(_filePath);
    }


    public async Task<List<ActivityRating>> LoadRatingsAsync()
    {
        if (!File.Exists(_filePath))
            return new List<ActivityRating>();

        string json = await File.ReadAllTextAsync(_filePath);

        return JsonSerializer.Deserialize<List<ActivityRating>>(json) ?? new List<ActivityRating>();
    }

    public async Task SaveRatingAsync(ActivityRating rating)
    {
        List<ActivityRating> ratings = await LoadRatingsAsync();

        ratings.Add(rating);

        string json = JsonSerializer.Serialize(ratings, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        await File.WriteAllTextAsync(_filePath, json);
    }
}