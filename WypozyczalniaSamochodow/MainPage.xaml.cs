namespace WypozyczalniaSamochodow
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await App.Baza.UtworzTabele();
            await App.Baza.DodajPrzykladoweSamochody();
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {
        }
    }
}