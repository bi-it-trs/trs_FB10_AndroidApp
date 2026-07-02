using FerienPlausch.Pages;
namespace FerienPlausch
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(JsonViewPage), typeof(JsonViewPage));
            Routing.RegisterRoute(nameof(ActivityDetailPage), typeof(ActivityDetailPage));
        }
    }
}
