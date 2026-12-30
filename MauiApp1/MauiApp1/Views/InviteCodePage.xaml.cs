namespace MauiApp1.Views;

public partial class InviteCodePage : ContentPage
{
    private bool _isChildInfoExpanded;

    public InviteCodePage()
    {
        InitializeComponent();
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnJoinClicked(object sender, EventArgs e)
    {
        var code = InviteCodeEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(code))
        {
            await DisplayAlert("Код", "Введіть код запрошення.", "OK");
            return;
        }

        await Shell.Current.GoToAsync(nameof(GuestProfilesPage));
    }

    private async void OnHowToGetInviteTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert(
            "Запрошення",
            "Попросіть адміністратора сімейної групи згенерувати код у налаштуваннях групи.",
            "OK");
    }

    private void OnToggleChildAccountInfoTapped(object sender, TappedEventArgs e)
    {
        _isChildInfoExpanded = !_isChildInfoExpanded;
        ChildAccountInfoBorder.IsVisible = _isChildInfoExpanded;
        ChildAccountToggleLabel.Text = _isChildInfoExpanded
            ? "Згорнути пояснення ▴"
            : "Детальніше про акаунт дитини ▾";
    }
}