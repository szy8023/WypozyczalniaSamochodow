using WypozyczalniaSamochodow.Models;

namespace WypozyczalniaSamochodow.Views
{
    public partial class SzczegolyPage : ContentPage
    {
        private Samochod samochod;

        public SzczegolyPage(Samochod wybranySamochod)
        {
            InitializeComponent();

            samochod = wybranySamochod;

            BindingContext = samochod;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await App.Baza.AktualizujDostepnosc();

            var aktualny = await App.Baza.PobierzSamochod(
                samochod.Id);

            if (aktualny != null)
            {
                samochod = aktualny;
                BindingContext = samochod;
            }
        }

        private async void Wypozycz_Clicked(
            object sender, EventArgs e)
        {
            await Navigation.PushAsync(
                new WypozyczeniePage(samochod));
        }
    }
}