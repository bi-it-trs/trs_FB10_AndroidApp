using FerienPlausch.Data;
using FerienPlausch.Models;
using FerienPlausch.Pages;

namespace FerienPlausch;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        ActivitiesCollectionView.ItemsSource = DemoData.Activities;
    }

    private async void OnActivitySelected(object sender, SelectionChangedEventArgs e)
    {
        HolidayActivity? selectedActivity = e.CurrentSelection.FirstOrDefault() as HolidayActivity;

        if (selectedActivity == null)
            return;

        await Shell.Current.GoToAsync(nameof(ActivityDetailPage), true, new Dictionary<string, object>
        {
            { "activity", selectedActivity }
        });

        ActivitiesCollectionView.SelectedItem = null;
    }

    private async void OnShowJsonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(JsonViewPage));
    }
}