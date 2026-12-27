using MauiApp1.Views;

namespace MauiApp1
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(SignInPage), typeof(SignInPage));
            Routing.RegisterRoute(nameof(SignUpPage), typeof(SignUpPage));
            Routing.RegisterRoute(nameof(InviteCodePage), typeof(InviteCodePage));
            Routing.RegisterRoute(nameof(GuestProfilesPage), typeof(GuestProfilesPage));
        }
    }
}
