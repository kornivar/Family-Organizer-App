using System.Collections.ObjectModel;
using MauiApp1.Models;
using MauiApp1.Services;

namespace MauiApp1.Views;

public partial class GuestProfilesPage : ContentPage
{
    private static readonly Color DefaultStroke = Color.FromArgb("#C8C8C8");
    private static readonly Color ErrorStroke = Color.FromArgb("#D92D20");

    private readonly ObservableCollection<GuestProfile> _profiles =
    [
        new() { Id = "g1", DisplayName = "Максим", AvatarSource = "panda_128.png", HasPassword = true },
        new() { Id = "g2", DisplayName = "Софія", AvatarSource = "cat_128.png", HasPassword = false }
    ];

    private GuestProfile? _selectedProfile;
    private bool _isNavigating;

    public GuestProfilesPage()
    {
        InitializeComponent();
        ProfilesCollectionView.ItemsSource = _profiles;
        SetMode(showCreate: _profiles.Count == 0);
    }

    private void SetMode(bool showCreate)
    {
        ListModeGrid.IsVisible = !showCreate;
        CreateModeScrollView.IsVisible = showCreate;
        HeaderTitleLabel.Text = showCreate ? "Новий гість" : "Гостьові акаунти";

        if (showCreate)
        {
            ClearCreateErrors();
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        if (PasswordOverlay.IsVisible)
        {
            ClosePasswordOverlay();
            return;
        }

        if (CreateModeScrollView.IsVisible && _profiles.Count > 0)
        {
            SetMode(showCreate: false);
            return;
        }

        if (_isNavigating)
            return;

        _isNavigating = true;
        try
        {
        await Shell.Current.GoToAsync("..");
    }
        finally
        {
            _isNavigating = false;
        }
    }

    private void OnSwitchToCreateClicked(object sender, EventArgs e) =>
        SetMode(showCreate: true);


    private void OnUsePasswordToggled(object sender, ToggledEventArgs e)
    {
        GuestPasswordSection.IsVisible = e.Value;
        if (!e.Value)
        {
            GuestPasswordEntry.Text = string.Empty;
            ClearFieldError(GuestPasswordBorder, GuestPasswordErrorLabel);
        }
    }

    private async void OnProfileTapped(object sender, TappedEventArgs e)
    {
        if (PasswordOverlay.IsVisible || _isNavigating)
            return;

        if (e.Parameter is not GuestProfile profile)
        {
            return;
        }

        if (!profile.HasPassword)
        {
            await NavigateToMainAsync();
            return;
        }

        _selectedProfile = profile;
        OverlayTitleLabel.Text = $"PIN-код для {profile.DisplayName}";
        OverlayPasswordEntry.Text = string.Empty;
        ClearFieldError(OverlayPasswordBorder, OverlayPasswordErrorLabel);
        PasswordOverlay.IsVisible = true;
    }

    private void OnOverlayBackdropTapped(object sender, TappedEventArgs e) =>
        ClosePasswordOverlay();

    private void OnCancelPasswordOverlayClicked(object sender, EventArgs e) =>
        ClosePasswordOverlay();

    private void ClosePasswordOverlay()
    {
        PasswordOverlay.IsVisible = false;
        _selectedProfile = null;
        OverlayPasswordEntry.Text = string.Empty;
        ClearFieldError(OverlayPasswordBorder, OverlayPasswordErrorLabel);
    }

    private async void OnConfirmPasswordOverlayClicked(object sender, EventArgs e)
    {
        ClearFieldError(OverlayPasswordBorder, OverlayPasswordErrorLabel);

        var (isValid, errorMessage) = AuthValidationService.ValidatePin(OverlayPasswordEntry.Text);
        if (!isValid)
        {
            SetFieldError(OverlayPasswordBorder, OverlayPasswordErrorLabel, errorMessage!);
            return;
        }

        // When connecting to the API, the PIN will be verified on the server
        _ = _selectedProfile;

        ClosePasswordOverlay();
        await NavigateToMainAsync();
    }

    private async void OnCreateGuestClicked(object sender, EventArgs e)
    {
        ClearCreateErrors();

        var hasErrors = false;
        var name = GuestNameEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            SetFieldError(GuestNameBorder, GuestNameErrorLabel, "Введіть ім'я або нікнейм.");
            hasErrors = true;
        }

        var usePin = UsePasswordSwitch.IsToggled;
        if (usePin)
        {
            var (isValid, errorMessage) = AuthValidationService.ValidatePin(GuestPasswordEntry.Text);
            if (!isValid)
            {
                SetFieldError(GuestPasswordBorder, GuestPasswordErrorLabel, errorMessage!);
                hasErrors = true;
            }
        }

        if (hasErrors)
        {
            return;
        }

        _profiles.Add(new GuestProfile
        {
            Id = Guid.NewGuid().ToString("N"),
            DisplayName = name!,
            AvatarSource = "avatar_default.png",
            HasPassword = usePin
        });

        GuestNameEntry.Text = string.Empty;
        GuestPasswordEntry.Text = string.Empty;
        UsePasswordSwitch.IsToggled = false;
        ClearCreateErrors();

        await NavigateToMainAsync();
    }

    private async Task NavigateToMainAsync()
    {
        if (_isNavigating)
            return;

        _isNavigating = true;
        try
        {
        await Shell.Current.GoToAsync($"//{nameof(MainPage)}");
    }
        finally
        {
            _isNavigating = false;
        }
    }

    private void OnGuestNameTextChanged(object sender, TextChangedEventArgs e) =>
        ClearFieldError(GuestNameBorder, GuestNameErrorLabel);

    private void OnGuestPinTextChanged(object sender, TextChangedEventArgs e) =>
        ClearFieldError(GuestPasswordBorder, GuestPasswordErrorLabel);

    private void OnOverlayPinTextChanged(object sender, TextChangedEventArgs e) =>
        ClearFieldError(OverlayPasswordBorder, OverlayPasswordErrorLabel);

    private void ClearCreateErrors()
    {
        ClearFieldError(GuestNameBorder, GuestNameErrorLabel);
        ClearFieldError(GuestPasswordBorder, GuestPasswordErrorLabel);
    }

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
}