using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace HolaMundoControles02
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        

        private void Button_Clicked(object sender, EventArgs e)
        {
            string nombre;
            nombre = EntryNombre.Text.Trim();
            Toast.Make($"Hola {nombre}", ToastDuration.Long, 14).Show();
        }
    }

}
