using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using HolaMundoInicioDeSesion.Services;

namespace HolaMundoInicioDeSesion
{
    public partial class MainPage : ContentPage
    {
        InicioDeSesionService _service;
        
        public MainPage()
        {
            InitializeComponent();
            _service = new InicioDeSesionService();
        }
        public MainPage(InicioDeSesionService inicioDeSesionService)
        {
            InitializeComponent();            
            _service = inicioDeSesionService;
        }

        

        private void Button_Clicked(System.Object sender, System.EventArgs e)
        {
            string usuario;            
            string contrasena;
            bool resultado;

            usuario = EntryUsuario.Text;
            contrasena = EntryContrasena.Text;
            resultado = _service.IniciarSesion(usuario, contrasena);

            if(resultado)
            {
                Toast.Make("Bienvenido" + usuario, ToastDuration.Long, 14).Show();
            }
            else
            {
                Toast.Make("Usuario y/o contraseña son incorrectos", ToastDuration.Long, 14).Show();
            }
        }
    }

}
