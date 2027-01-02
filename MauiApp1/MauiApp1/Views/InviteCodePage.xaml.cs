using MauiApp1.Services;

namespace MauiApp1.Views;

public partial class InviteCodePage : ContentPage
{
    private static readonly Color DefaultStroke = Color.FromArgb("#C8C8C8");
    private static readonly Color ErrorStroke = Color.FromArgb("#D92D20");

    public InviteCodePage()
    {
        InitializeComponent();
    }

    private async void OnJoinClicked(object sender, EventArgs e)
    {
        ClearCodeError();

        var (isValid, errorMessage) = AuthValidationService.ValidateInviteCode(InviteCodeEntry.Text);
        if (!isValid)
        {
            InviteCodeBorder.Stroke = ErrorStroke;
            InviteCodeErrorLabel.Text = errorMessage!;
            InviteCodeErrorLabel.IsVisible = true;
            return;
        }

        await Shell.Current.GoToAsync(nameof(GuestProfilesPage));
    }

    private void OnInviteCodeTextChanged(object sender, TextChangedEventArgs e)
    {
        ClearCodeError();

        if (string.IsNullOrEmpty(e.NewTextValue))
            return;

        var upper = e.NewTextValue.ToUpperInvariant();
        if (upper != e.NewTextValue)
        {
            InviteCodeEntry.Text = upper;
        }
    }

    private void ClearCodeError()
    {
        InviteCodeBorder.Stroke = DefaultStroke;
        InviteCodeErrorLabel.Text = string.Empty;
        InviteCodeErrorLabel.IsVisible = false;
    }

    private async void OnBackClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("..");

    private async void OnHowToGetInviteTapped(object sender, TappedEventArgs e) =>
        await DisplayAlert("Запрошення", "Попросіть адміністратора сімейної групи надіслати код у форматі FAM-XXXXXX.", "OK");

    private void OnToggleChildAccountInfoTapped(object sender, TappedEventArgs e)
    {
        ChildAccountInfoBorder.IsVisible = !ChildAccountInfoBorder.IsVisible;
        ChildAccountToggleLabel.Text = ChildAccountInfoBorder.IsVisible
            ? "Детальніше про гостьовий акаунт дитини ▴"
            : "Детальніше про гостьовий акаунт дитини ▾";
    }
}