using WypozyczalniaSamochodow.Models;

namespace WypozyczalniaSamochodow.Views
{
    public partial class WypozyczeniePage : ContentPage
    {
        private Samochod samochod;
        private int liczbaDni;
        private double koszt;
        private bool gotowy;

        public WypozyczeniePage(Samochod wybranySamochod)
        {
            InitializeComponent();

            samochod = wybranySamochod;
            BindingContext = samochod;

            DataOdbioru.MinimumDate = DateTime.Today;
            DataOdbioru.Date = DateTime.Today;

            DataZwrotu.MinimumDate = DateTime.Today.AddDays(1);
            DataZwrotu.Date = DateTime.Today.AddDays(1);

            gotowy = true;

            ObliczKoszt();
        }

        private void Data_Changed(
    object sender, DateChangedEventArgs e)
        {
            if (!gotowy)
                return;

            DateTime odbior =
                DataOdbioru.Date ?? DateTime.Today;

            DataZwrotu.MinimumDate = odbior.AddDays(1);

            if (DataZwrotu.Date == null ||
                DataZwrotu.Date <= odbior)
            {
                DataZwrotu.Date = odbior.AddDays(1);
            }

            ObliczKoszt();
        }

        private void ObliczKoszt()
        {
            DateTime odbior =
                DataOdbioru.Date ?? DateTime.Today;

            DateTime zwrot =
                DataZwrotu.Date ?? odbior.AddDays(1);

            liczbaDni = (zwrot - odbior).Days;

            koszt = liczbaDni * samochod.CenaZaDobe;

            LiczbaDniLabel.Text =
                "Liczba dni: " + liczbaDni;

            KosztLabel.Text =
                $"Łączny koszt: {koszt:0.00} zł";
        }

        private async void Zatwierdz_Clicked(
            object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ImieEntry.Text) ||
                string.IsNullOrWhiteSpace(NazwiskoEntry.Text) ||
                string.IsNullOrWhiteSpace(TelefonEntry.Text) ||
                string.IsNullOrWhiteSpace(EmailEntry.Text))
            {
                await DisplayAlert(
                    "Błąd",
                    "Uzupełnij wszystkie dane klienta.",
                    "OK");

                return;
            }

            if (TelefonEntry.Text.Length != 9 ||
                !TelefonEntry.Text.All(char.IsDigit))
            {
                await DisplayAlert(
                    "Błąd",
                    "Podaj poprawny numer telefonu.",
                    "OK");

                return;
            }

            if (!EmailEntry.Text.Contains("@") ||
                !EmailEntry.Text.Contains("."))
            {
                await DisplayAlert(
                    "Błąd",
                    "Podaj poprawny adres e-mail.",
                    "OK");

                return;
            }

            if (liczbaDni <= 0)
            {
                await DisplayAlert(
                    "Błąd",
                    "Wybierz poprawny termin.",
                    "OK");

                return;
            }

            ZatwierdzButton.IsEnabled = false;

            try
            {
                Samochod aktualnySamochod =
                    await App.Baza.PobierzSamochod(samochod.Id);

                if (aktualnySamochod == null ||
                    !aktualnySamochod.Dostepny)
                {
                    await DisplayAlert(
                        "Błąd",
                        "Samochód jest już niedostępny.",
                        "OK");

                    return;
                }

                bool potwierdzenie = await DisplayAlert(
                    "Potwierdzenie",
                    $"Koszt wypożyczenia: {koszt:0.00} zł",
                    "Potwierdź",
                    "Anuluj");

                if (!potwierdzenie)
                    return;

                Klient klient = new Klient
                {
                    Imie = ImieEntry.Text.Trim(),
                    Nazwisko = NazwiskoEntry.Text.Trim(),
                    Telefon = TelefonEntry.Text.Trim(),
                    Email = EmailEntry.Text.Trim()
                };

                Wypozyczenie wypozyczenie = new Wypozyczenie
                {
                    SamochodId = samochod.Id,
                    DataOd = DataOdbioru.Date ?? DateTime.Today,
                    DataDo = DataZwrotu.Date ?? DateTime.Today.AddDays(1),
                    Koszt = koszt,
                    Status = "Aktywne"
                };

                await App.Baza.DodajWypozyczenie(
                    klient, wypozyczenie);

                samochod.Dostepny = false;

                await DisplayAlert(
                    "Sukces",
                    "Samochód został wypożyczony.",
                    "OK");

                await Navigation.PopToRootAsync();
            }
            catch (Exception)
            {
                await DisplayAlert(
                    "Błąd",
                    "Nie udało się zapisać wypożyczenia.",
                    "OK");
            }
            finally
            {
                ZatwierdzButton.IsEnabled = true;
            }
        }
    }
}