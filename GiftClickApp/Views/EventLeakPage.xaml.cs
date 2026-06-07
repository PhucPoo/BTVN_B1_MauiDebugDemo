using MauiDebugDemo.ViewModels;

namespace MauiDebugDemo.Views;

public partial class EventLeakPage : ContentPage
{
    public EventLeakPage()
    {
        InitializeComponent();
        BindingContext = new EventLeakPageViewModel();
    }
}