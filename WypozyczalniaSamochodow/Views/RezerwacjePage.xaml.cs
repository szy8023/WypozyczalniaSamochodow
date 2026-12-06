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

            await App.Baza.AktualizujDostepnosc();

            rezerwacje = await App.Baza.PobierzRezerwacje();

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
                    .Where(r => r.Status != "Zakończone")
                    .OrderBy(r => r.DataOd)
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
                Color.FromArgb("#E1E5EA");

            HistoriaButton.TextColor =
                Color.FromArgb("#172C49");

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
                Color.FromArgb("#E1E5EA");

            AktywneButton.TextColor =
                Color.FromArgb("#172C49");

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
                bool potwierdzenie =
                    await DisplayAlertAsync(
                        "Zwrot samochodu",
                        "Czy na pewno chcesz zwrócić samochód?",
                        "Tak",
                        "Nie");

                if (!potwierdzenie)
                    return;

                await App.Baza.ZwrocSamochod(id);

                await DisplayAlertAsync(
                    "Sukces",
                    "Samochód został zwrócony.",
                    "OK");

                await OdswiezRezerwacje();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Błąd",
                    ex.Message,
                    "OK");
            }
            finally
            {
                przycisk.IsEnabled = true;
            }
        }
    }
}