using FerienPlausch.Data;
using FerienPlausch.Models;

namespace FerienPlausch;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        ActivitiesCollectionView.ItemsSource = DemoData.Activities;
    }

    private void OnActivitySelected(object sender, SelectionChangedEventArgs e)
    {
        HolidayActivity? selectedActivity = e.CurrentSelection.FirstOrDefault() as HolidayActivity;

        if (selectedActivity == null)
            return;

        SelectedTitleLabel.Text = selectedActivity.Title;
        SelectedLocationLabel.Text = $"Ort: {selectedActivity.Location}";
        SelectedAgeLabel.Text = $"Alter: {selectedActivity.MinAge} bis {selectedActivity.MaxAge} Jahre";
        SelectedDescriptionLabel.Text = selectedActivity.Description;
    }
}