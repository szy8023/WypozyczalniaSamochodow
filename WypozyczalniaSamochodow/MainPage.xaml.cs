using WypozyczalniaSamochodow.Models;
using WypozyczalniaSamochodow.Views;

namespace WypozyczalniaSamochodow
{
    public partial class MainPage : ContentPage
    {
        private List<Samochod> samochody =
            new List<Samochod>();

        public MainPage()
        {
            InitializeComponent();

            FiltrKategorii.SelectedIndex = 0;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await App.Baza.UtworzTabele();

            await App.Baza.DodajPrzykladoweSamochody();

            await App.Baza.AktualizujDostepnosc();

            samochody = await App.Baza.PobierzSamochody();

            FiltrujSamochody();
        }

        private void Wyszukiwarka_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            FiltrujSamochody();
        }

        private void FiltrKategorii_Changed(
            object sender, EventArgs e)
        {
            FiltrujSamochody();
        }

        private void FiltrujSamochody()
        {
            string tekst =
                Wyszukiwarka.Text?.ToLower() ?? "";

            string kategoria =
                FiltrKategorii.SelectedItem?.ToString()
                ?? "Wszystkie";

            var wynik = samochody
                .Where(s =>
                    (s.Marka + " " + s.Model)
                    .ToLower().Contains(tekst))
                .ToList();

            if (kategoria != "Wszystkie")
            {
                wynik = wynik
                    .Where(s => s.Kategoria == kategoria)
                    .ToList();
            }

            ListaSamochodow.ItemsSource = wynik;
        }

        private async void Szczegoly_Clicked(
            object sender, EventArgs e)
        {
            Button przycisk = (Button)sender;

            Samochod samochod =
                (Samochod)przycisk.CommandParameter;

            await Navigation.PushAsync(
                new SzczegolyPage(samochod));
        }
    }
}