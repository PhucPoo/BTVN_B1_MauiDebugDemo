using MauiDebugDemo.ViewModels;

namespace MauiDebugDemo.Views;

public partial class ThreadCrashPage : ContentPage
{
    public ThreadCrashPage()
    {
        InitializeComponent();
        BindingContext = new ThreadCrashPageViewModel();
    }
}