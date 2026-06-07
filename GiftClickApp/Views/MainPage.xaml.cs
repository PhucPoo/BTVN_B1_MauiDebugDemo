using System.Diagnostics;

namespace MauiDebugDemo.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async Task NavigateSafelyAsync(Page page)
    {
        try
        {
            var nav = Shell.Current?.Navigation;
            if (nav == null)
            {
                Debug.WriteLine("[NAV] Shell.Current.Navigation is null - cannot navigate");
                await DisplayAlert("Navigation error", "Navigation service unavailable.", "OK");
                return;
            }

            await nav.PushAsync(page);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[NAV ERROR] {ex}");
            await DisplayAlert("Navigation error", ex.Message, "OK");
        }
    }

    private async void OnThreadCrashClicked(object sender, EventArgs e)
        => await NavigateSafelyAsync(new ThreadCrashPage());

    private async void OnUIFreezeClicked(object sender, EventArgs e)
        => await NavigateSafelyAsync(new UIFreezePage());

    private async void OnRaceConditionClicked(object sender, EventArgs e)
        => await NavigateSafelyAsync(new RaceConditionPage());

    private async void OnEventLeakClicked(object sender, EventArgs e)
        => await NavigateSafelyAsync(new EventLeakPage());

    private async void OnTimerLeakClicked(object sender, EventArgs e)
        => await NavigateSafelyAsync(new TimerLeakPage());

    private async void OnSingletonLeakClicked(object sender, EventArgs e)
        => await NavigateSafelyAsync(new SingletonLeakPage());
}