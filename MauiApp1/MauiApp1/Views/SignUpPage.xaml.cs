namespace MauiApp1.Views;

public partial class SignUpPage : ContentPage
{
    public SignUpPage()
    {
        InitializeComponent();
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//{nameof(MainPage)}");
    }

    private async void OnSignInTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SignInPage));
    }

    private async void OnInviteLinkTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(InviteCodePage));
    }

    private async void OnGoogleSignUpTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("Google", "Заглушка реєстрації через Google.", "OK");
    }
}