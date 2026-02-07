namespace HolaMundoControles01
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
            string nombre = EntryNombre.Text;
            LabelNombre.Text = nombre;
            //int edad = int.Parse(EntryEdad.Text);
            if(int.TryParse(EntryEdad.Text, out int edad))
            {
                
            }
            else
            {
                DisplayAlert("Error", "No es un número", "OK");
            }
        }
    }

}
