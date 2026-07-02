namespace HelloWorld
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(AndereSeite), typeof(AndereSeite));
            Routing.RegisterRoute(nameof(WeitereSeite), typeof(WeitereSeite));
        }
    }
}
