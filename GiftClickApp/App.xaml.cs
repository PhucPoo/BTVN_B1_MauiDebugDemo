using MauiDebugDemo.Views;

namespace MauiDebugDemo
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new AppShell();
        }
        public App(MainPage page)
        {
            InitializeComponent();

            MainPage = new NavigationPage(page);
        }
    }
}