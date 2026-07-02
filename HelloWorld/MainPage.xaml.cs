namespace HelloWorld
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
            if (count % 10 == 0 && count < 11)
                DisplayAlertAsync("Button has been Clicked 10 Times", "Dont you have a hobby?", "No");
            if (count % 10 == 0 && count > 11)
                DisplayAlertAsync("Button has been Clicked alot lately", "You really dont have a hobby...", "Yes i don't have a hobby");
        }

        private async void OnAndereSeiteClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(AndereSeite));
        }
        private async void OnWeitereSeiteClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(WeitereSeite));
        }
    }
}
