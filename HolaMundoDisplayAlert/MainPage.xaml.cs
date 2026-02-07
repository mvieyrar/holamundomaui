using System.Threading.Tasks;

namespace HolaMundoDisplayAlert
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
            //await DisplayAlert("Hola Mundo", "Saludos", "Cancelar");
            bool respuesta = await DisplayAlert("Borrar", "¿Deseas borrar el elemento?", "Aceptar", "Cancelar");
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            string[] frutas = {"Manzana", "Pera", "Naranja", "Plátano"};
            var data = await DisplayActionSheet("Titulo", "Cancelar", "Aceptar", frutas);
            Console.WriteLine(data);
        }
    }

}
