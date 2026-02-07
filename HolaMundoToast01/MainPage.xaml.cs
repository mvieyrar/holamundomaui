using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace HolaMundoToast01
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {
            Toast.Make("Hola, Mundo!", ToastDuration.Short).Show();

        }
    }

}
