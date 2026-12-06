using WypozyczalniaSamochodow.Models;

namespace WypozyczalniaSamochodow.Views
{
    public partial class RezerwacjePage : ContentPage
    {
        private List<RezerwacjaInfo> rezerwacje =
            new List<RezerwacjaInfo>();

        private bool pokazHistorie = false;

        public RezerwacjePage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await OdswiezRezerwacje();
        }

        private async Task OdswiezRezerwacje()
        {
            await App.Baza.UtworzTabele();

            rezerwacje =
                await App.Baza.PobierzRezerwacje();

            FiltrujRezerwacje();
        }

        private void FiltrujRezerwacje()
        {
            if (pokazHistorie)
            {
                ListaRezerwacji.ItemsSource = rezerwacje
                    .Where(r => r.Status == "Zakończone")
                    .ToList();
            }
            else
            {
                ListaRezerwacji.ItemsSource = rezerwacje
                    .Where(r => r.Status == "Aktywne")
                    .ToList();
            }
        }

        private void Aktywne_Clicked(
            object sender, EventArgs e)
        {
            pokazHistorie = false;

            AktywneButton.BackgroundColor =
                Color.FromArgb("#172C49");

            AktywneButton.TextColor = Colors.White;

            HistoriaButton.BackgroundColor =
                Color.FromArgb("#DDDDDD");

            HistoriaButton.TextColor = Colors.Black;

            FiltrujRezerwacje();
        }

        private void Historia_Clicked(
            object sender, EventArgs e)
        {
            pokazHistorie = true;

            HistoriaButton.BackgroundColor =
                Color.FromArgb("#172C49");

            HistoriaButton.TextColor = Colors.White;

            AktywneButton.BackgroundColor =
                Color.FromArgb("#DDDDDD");

            AktywneButton.TextColor = Colors.Black;

            FiltrujRezerwacje();
        }

        private async void Zwroc_Clicked(
            object sender, EventArgs e)
        {
            Button przycisk = (Button)sender;

            int id = (int)przycisk.CommandParameter;

            przycisk.IsEnabled = false;

            try
            {
                bool potwierdzenie = await DisplayAlert(
                    "Zwrot samochodu",
                    "Czy na pewno chcesz zakończyć wypożyczenie?",
                    "Tak",
                    "Nie");

                if (!potwierdzenie)
                    return;

                await App.Baza.ZwrocSamochod(id);

                await DisplayAlert(
                    "Sukces",
                    "Samochód został zwrócony.",
                    "OK");

                await OdswiezRezerwacje();
            }
            catch (Exception)
            {
                await DisplayAlert(
                    "Błąd",
                    "Nie udało się zwrócić samochodu.",
                    "OK");
            }
            finally
            {
                przycisk.IsEnabled = true;
            }
        }
    }
}