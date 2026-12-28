using System.Collections.ObjectModel;
using MauiApp1.Models;
using MauiApp1.Services;

namespace MauiApp1.Views;

public partial class GuestProfilesPage : ContentPage
{

    private readonly ObservableCollection<GuestProfile> _profiles =
    [
        new() { Id = "g1", DisplayName = "Максим", AvatarSource = "panda_128.png", HasPassword = true },
        new() { Id = "g2", DisplayName = "Софія", AvatarSource = "cat_128.png", HasPassword = false }
    ];

    private GuestProfile? _selectedProfile;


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
        BackToListButton.IsVisible = _profiles.Count > 0;
        HeaderTitleLabel.Text = showCreate ? "Новий гість" : "Гостьові акаунти";
    }


    private async void OnBackClicked(object sender, EventArgs e)
    {
        if (PasswordOverlay.IsVisible)
        {
            PasswordOverlay.IsVisible = false;
            _selectedProfile = null;
            return;
        }

        if (CreateModeScrollView.IsVisible && _profiles.Count > 0)
        {
            SetMode(showCreate: false);
            return;
        }

        await Shell.Current.GoToAsync("..");
    }


    private void OnSwitchToCreateClicked(object sender, EventArgs e)
    {
        SetMode(showCreate: true);
    }


    private void OnBackToListClicked(object sender, EventArgs e)
    {
        SetMode(showCreate: false);
    }


    private void OnUsePasswordToggled(object sender, ToggledEventArgs e)
    {
        GuestPasswordSection.IsVisible = e.Value;
        if (!e.Value)
        {
            GuestPasswordEntry.Text = string.Empty;
        }
    }


    private async void OnProfileTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is not GuestProfile profile)
        {
            return;
        }

        if (!profile.HasPassword)
        {
            await Shell.Current.GoToAsync($"//{nameof(MainPage)}");
            return;
        }

        _selectedProfile = profile;
        OverlayTitleLabel.Text = $"Пароль для {profile.DisplayName}";
        OverlayPasswordEntry.Text = string.Empty;
        PasswordOverlay.IsVisible = true;
    }

    private void OnCancelPasswordOverlayClicked(object sender, EventArgs e)
    {
        PasswordOverlay.IsVisible = false;
        _selectedProfile = null;
    }


    private async void OnConfirmPasswordOverlayClicked(object sender, EventArgs e)
    {
        var (isValid, errorMessage) = AuthValidationService.ValidatePin(OverlayPasswordEntry.Text);
        if (!isValid)
        {
            await DisplayAlert("Помилка", errorMessage!, "OK");
            return;
        }

        // When connecting to the API, the PIN will be verified on the server
        _ = _selectedProfile;

        PasswordOverlay.IsVisible = false;
        _selectedProfile = null;

        await Shell.Current.GoToAsync($"//{nameof(MainPage)}");
    }


    private async void OnCreateGuestClicked(object sender, EventArgs e)
    {
        var name = GuestNameEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlert("Помилка", "Введіть ім'я або нікнейм.", "OK");
            return;
        }

        var usePin = UsePasswordSwitch.IsToggled;
        if (usePin)
        {
            var (isValid, errorMessage) = AuthValidationService.ValidatePin(GuestPasswordEntry.Text);
            if (!isValid)
            {
                await DisplayAlert("Помилка", errorMessage!, "OK");
                return;
            }
        }

        _profiles.Add(new GuestProfile
        {
            Id = Guid.NewGuid().ToString("N"),
            DisplayName = name,
            AvatarSource = "avatar_default.png",
            HasPassword = usePin
        });

        GuestNameEntry.Text = string.Empty;
        GuestPasswordEntry.Text = string.Empty;
        UsePasswordSwitch.IsToggled = false;

        await Shell.Current.GoToAsync($"//{nameof(MainPage)}");
    }
}