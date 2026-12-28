using MauiApp1.Services;

namespace MauiApp1.Views;

public partial class SignUpPage : ContentPage
{
    public SignUpPage()
    {
        InitializeComponent();
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        var username = UsernameEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(username))
        {
            await DisplayAlert("Помилка", "Введіть ім'я або нікнейм.", "OK");
            return;
        }

        var (emailValid, emailError) = AuthValidationService.ValidateEmail(EmailEntry.Text);
        if (!emailValid)
        {
            await DisplayAlert("Помилка", emailError!, "OK");
            return;
        }

        var (passwordValid, passwordError) = AuthValidationService.ValidatePassword(PasswordEntry.Text);
        if (!passwordValid)
        {
            await DisplayAlert("Помилка", passwordError!, "OK");
            return;
        }

        if (PasswordEntry.Text != ConfirmPasswordEntry.Text)
        {
            await DisplayAlert("Помилка", "Паролі не збігаються.", "OK");
            return;
        }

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