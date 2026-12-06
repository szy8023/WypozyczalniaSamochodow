using WypozyczalniaSamochodow.Models;

namespace WypozyczalniaSamochodow.Views
{
    public partial class KlienciPage : ContentPage
    {
        private List<Klient> klienci = new List<Klient>();

        public KlienciPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await App.Baza.UtworzTabele();

            klienci = await App.Baza.PobierzKlientow();

            LiczbaKlientowLabel.Text =
                "Liczba klientów: " + klienci.Count;

            FiltrujKlientow();
        }

        private void Wyszukiwarka_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            FiltrujKlientow();
        }

        private void FiltrujKlientow()
        {
            string tekst =
                Wyszukiwarka.Text?.ToLower() ?? "";

            ListaKlientow.ItemsSource = klienci
                .Where(k =>
                    (k.Imie + " " + k.Nazwisko)
                        .ToLower().Contains(tekst) ||
                    k.Telefon.Contains(tekst) ||
                    k.Email.ToLower().Contains(tekst))
                .OrderBy(k => k.Nazwisko)
                .ToList();
        }
    }
}