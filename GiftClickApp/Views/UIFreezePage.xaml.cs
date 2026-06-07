using MauiDebugDemo.ViewModels;

namespace MauiDebugDemo.Views;

public partial class UIFreezePage : ContentPage
{
    public UIFreezePage()
    {
        InitializeComponent();
        BindingContext = new UIFreezePageViewModel();
    }
}