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

        private async void Wypozycz_Clicked(
            object sender, EventArgs e)
        {
            await DisplayAlert(
                "Wypożyczenie",
                "Wybrano: " + samochod.Marka + " " + samochod.Model,
                "OK");
        }
    }
}