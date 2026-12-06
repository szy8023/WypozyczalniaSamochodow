using WypozyczalniaSamochodow.Models;

namespace WypozyczalniaSamochodow.Views
{
    public partial class ZarzadzaniePage : ContentPage
    {
        public ZarzadzaniePage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await OdswiezListe();
        }

        private async Task OdswiezListe()
        {
            await App.Baza.UtworzTabele();

            ListaSamochodow.ItemsSource =
                await App.Baza.PobierzSamochody();
        }

        private async void Dodaj_Clicked(
            object sender, EventArgs e)
        {
            await Navigation.PushAsync(
                new EdycjaSamochoduPage(new Samochod()));
        }

        private async void Edytuj_Clicked(
            object sender, EventArgs e)
        {
            Button przycisk = (Button)sender;

            Samochod samochod =
                (Samochod)przycisk.CommandParameter;

            await Navigation.PushAsync(
                new EdycjaSamochoduPage(samochod));
        }

        private async void Usun_Clicked(
            object sender, EventArgs e)
        {
            Button przycisk = (Button)sender;

            Samochod samochod =
                (Samochod)przycisk.CommandParameter;

            bool potwierdzenie = await DisplayAlertAsync(
                "Usuwanie samochodu",
                "Czy na pewno chcesz usunąć " +
                samochod.Marka + " " + samochod.Model + "?",
                "Tak",
                "Nie");

            if (!potwierdzenie)
                return;

            int wynik =
                await App.Baza.UsunSamochod(samochod);

            if (wynik == 0)
            {
                await DisplayAlertAsync(
                    "Błąd",
                    "Nie można usunąć samochodu posiadającego historię wypożyczeń.",
                    "OK");

                return;
            }

            await DisplayAlertAsync(
                "Sukces",
                "Samochód został usunięty.",
                "OK");

            await OdswiezListe();
        }

        private async void Klienci_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new KlienciPage());
        }

        private async void Statystyki_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new StatystykiPage());
        }
    }
}