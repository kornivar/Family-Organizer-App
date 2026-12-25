namespace MauiApp1.Views;

public partial class SignInPage : ContentPage
{
    public SignInPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//{nameof(MainPage)}");
    }

    private async void OnInviteLinkTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(InviteCodePage));
    }

    private async void OnForgotPasswordTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("Password", "Password Reset Link.", "OK");
    }

    private async void OnGoogleSignUpTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("Google", "Sign in with Google.", "OK");
    }
}