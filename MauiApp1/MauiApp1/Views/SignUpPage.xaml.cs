using MauiApp1.Services;

namespace MauiApp1.Views;

public partial class SignUpPage : ContentPage
{
    private static readonly Color DefaultStroke = Color.FromArgb("#C8C8C8");
    private static readonly Color ErrorStroke = Color.FromArgb("#D92D20");

    public SignUpPage()
    {
        InitializeComponent();
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        ClearAllErrors();

        var hasErrors = false;

        if (string.IsNullOrWhiteSpace(UsernameEntry.Text))
        {
            SetFieldError(UsernameBorder, UsernameErrorLabel, "Введіть ім'я.");
            hasErrors = true;
        }

        var (emailValid, emailError) = AuthValidationService.ValidateEmail(EmailEntry.Text);
        if (!emailValid)
        {
            SetFieldError(EmailBorder, EmailErrorLabel, emailError!);
            hasErrors = true;
        }

        var (passwordValid, passwordError) = AuthValidationService.ValidatePassword(PasswordEntry.Text);
        if (!passwordValid)
        {
            SetFieldError(PasswordBorder, PasswordErrorLabel, passwordError!);
            hasErrors = true;
        }

        if (PasswordEntry.Text != ConfirmPasswordEntry.Text)
        {
            SetFieldError(ConfirmPasswordBorder, ConfirmPasswordErrorLabel, "Паролі не збігаються.");
            hasErrors = true;
        }

        if (hasErrors)
            return;

        await Shell.Current.GoToAsync($"//{nameof(MainPage)}");
    }

    private void OnUsernameTextChanged(object sender, TextChangedEventArgs e) =>
        ClearFieldError(UsernameBorder, UsernameErrorLabel);

    private void OnEmailTextChanged(object sender, TextChangedEventArgs e) =>
        ClearFieldError(EmailBorder, EmailErrorLabel);

    private void OnPasswordTextChanged(object sender, TextChangedEventArgs e) =>
        ClearFieldError(PasswordBorder, PasswordErrorLabel);

    private void OnConfirmPasswordTextChanged(object sender, TextChangedEventArgs e) =>
        ClearFieldError(ConfirmPasswordBorder, ConfirmPasswordErrorLabel);

    private static void SetFieldError(Border border, Label errorLabel, string message)
    {
        border.Stroke = ErrorStroke;
        errorLabel.Text = message;
        errorLabel.IsVisible = true;
    }

    private static void ClearFieldError(Border border, Label errorLabel)
    {
        border.Stroke = DefaultStroke;
        errorLabel.Text = string.Empty;
        errorLabel.IsVisible = false;
    }

    private void ClearAllErrors()
    {
        ClearFieldError(UsernameBorder, UsernameErrorLabel);
        ClearFieldError(EmailBorder, EmailErrorLabel);
        ClearFieldError(PasswordBorder, PasswordErrorLabel);
        ClearFieldError(ConfirmPasswordBorder, ConfirmPasswordErrorLabel);
    }

    private async void OnSignInTapped(object sender, TappedEventArgs e) =>
        await Shell.Current.GoToAsync(nameof(SignInPage));

    private async void OnInviteLinkTapped(object sender, TappedEventArgs e) =>
        await Shell.Current.GoToAsync(nameof(InviteCodePage));

    private async void OnGoogleSignUpTapped(object sender, TappedEventArgs e) =>
        await DisplayAlert("Google", "Заглушка реєстрації через Google.", "OK");
}