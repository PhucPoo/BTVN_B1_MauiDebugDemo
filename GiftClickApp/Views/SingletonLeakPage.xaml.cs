using MauiDebugDemo.ViewModels;

namespace MauiDebugDemo.Views;

public partial class SingletonLeakPage : ContentPage
{
    private readonly SingletonLeakPageViewModel _vm;

    public SingletonLeakPage()
    {
        InitializeComponent();
        _vm = new SingletonLeakPageViewModel();
        BindingContext = _vm;
    }
}