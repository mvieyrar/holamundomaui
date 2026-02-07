using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace HolaMundoE2Suma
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
            try
            {
                decimal numero1, numero2;

                if(string.IsNullOrEmpty(EntryNumero1.Text) || string.IsNullOrEmpty(EntryNumero2.Text))
                {
                    DisplayAlert("Error", "Por favor ingrese ambos números.", "OK");
                    return;
                } else {                     
                    numero1 = Convert.ToDecimal(EntryNumero1.Text);
                    numero2 = Convert.ToDecimal(EntryNumero2.Text);
                    decimal suma = numero1 + numero2;
                    Toast.Make($"La suma es: {suma}", ToastDuration.Long).Show();

                }
            }
            catch (Exception)
            {

                DisplayAlert("Error", "Por favor intente nuevamente.", "OK");
            }
        }
    }

}
