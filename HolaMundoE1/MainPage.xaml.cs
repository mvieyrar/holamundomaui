using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using System.Threading.Tasks;

namespace HolaMundoE1
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCounterClicked(object sender, EventArgs e)
        {
            string result = await DisplayPromptAsync("Nombre", "¿Cual es su nombre?");
            await Toast.Make($"Nombre {result}", ToastDuration.Short).Show();
        }
    }

}
