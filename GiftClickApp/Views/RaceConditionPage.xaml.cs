using MauiDebugDemo.ViewModels;

namespace MauiDebugDemo.Views;

public partial class RaceConditionPage : ContentPage
{
    private readonly RaceConditionPageViewModel _vm;

    public RaceConditionPage()
    {
        InitializeComponent();
        _vm = new RaceConditionPageViewModel();
    }

    private async void OnBugDemoClicked(object sender, EventArgs e)
    {
        _ = _vm; // keep reference
        BugResultLabel.Text = "Đang chạy 1000 tasks song song...";
        BugBtn.IsEnabled = false;

        var result = await _vm.RunUnsafeCounterAsync();

        BugResultLabel.Text = result;
        BugBtn.IsEnabled = true;
    }

    private async void OnFixInterlockedClicked(object sender, EventArgs e)
    {
        Fix1ResultLabel.Text = "Đang chạy với Interlocked...";
        Fix1Btn.IsEnabled = false;

        var result = await _vm.RunInterlockedAsync();

        Fix1ResultLabel.Text = result;
        Fix1Btn.IsEnabled = true;
    }

    private async void OnFixSemaphoreClicked(object sender, EventArgs e)
    {
        Fix2ResultLabel.Text = "Đang chạy với SemaphoreSlim...";
        Fix2Btn.IsEnabled = false;

        var result = await _vm.RunSemaphoreAsync();

        Fix2ResultLabel.Text = result;
        Fix2Btn.IsEnabled = true;
    }
}