using MauiApp1.Services;

namespace MauiApp1.Views;

public partial class SignInPage : ContentPage
{
    private static readonly Color DefaultStroke = Color.FromArgb("#C8C8C8");
    private static readonly Color ErrorStroke = Color.FromArgb("#D92D20");

    public SignInPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        ClearFieldError(EmailBorder, EmailErrorLabel);
        ClearFieldError(PasswordBorder, PasswordErrorLabel);

        var hasErrors = false;

        var (emailValid, emailError) = AuthValidationService.ValidateEmail(EmailEntry.Text);
        if (!emailValid)
        {
            EmailBorder.Stroke = ErrorStroke;
            EmailErrorLabel.Text = emailError!;
            EmailErrorLabel.IsVisible = true;
            hasErrors = true;
        }

        if (string.IsNullOrEmpty(PasswordEntry.Text))
        {
            PasswordBorder.Stroke = ErrorStroke;
            PasswordErrorLabel.Text = "Введіть пароль.";
            PasswordErrorLabel.IsVisible = true;
            hasErrors = true;
        }

        if (hasErrors)
            return;

        await Shell.Current.GoToAsync($"//{nameof(MainPage)}");
    }

    private void OnEmailTextChanged(object sender, TextChangedEventArgs e) =>
        ClearFieldError(EmailBorder, EmailErrorLabel);

    private void OnPasswordTextChanged(object sender, TextChangedEventArgs e) =>
        ClearFieldError(PasswordBorder, PasswordErrorLabel);

    private static void ClearFieldError(Border border, Label errorLabel)
    {
        border.Stroke = DefaultStroke;
        errorLabel.Text = string.Empty;
        errorLabel.IsVisible = false;
    }

    private async void OnForgotPasswordTapped(object sender, TappedEventArgs e) =>
        await DisplayAlert("Пароль", "Відновлення пароля буде доступне після підключення бекенду.", "OK");

    private async void OnInviteLinkTapped(object sender, TappedEventArgs e) =>
        await Shell.Current.GoToAsync(nameof(InviteCodePage));

    private async void OnGoogleSignUpTapped(object sender, TappedEventArgs e) =>
        await DisplayAlert("Google", "Заглушка входу через Google.", "OK");
}