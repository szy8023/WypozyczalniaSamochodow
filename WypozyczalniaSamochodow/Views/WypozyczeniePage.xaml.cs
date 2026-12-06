using WypozyczalniaSamochodow.Models;

namespace WypozyczalniaSamochodow.Views
{
    public partial class WypozyczeniePage : ContentPage
    {
        private Samochod samochod;
        private int liczbaDni;
        private double koszt;
        private bool gotowy = false;

        public WypozyczeniePage(Samochod wybranySamochod)
        {
            InitializeComponent();

            samochod = wybranySamochod;
            BindingContext = samochod;

            DataOdbioru.MinimumDate = DateTime.Today;
            DataZwrotu.MinimumDate = DateTime.Today.AddDays(1);

            DataOdbioru.Date = DateTime.Today;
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
                koszt.ToString("N2") + " zł";
        }

        private async void Zatwierdz_Clicked(
            object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ImieEntry.Text) ||
                string.IsNullOrWhiteSpace(NazwiskoEntry.Text) ||
                string.IsNullOrWhiteSpace(TelefonEntry.Text) ||
                string.IsNullOrWhiteSpace(EmailEntry.Text))
            {
                await DisplayAlertAsync(
                    "Błąd",
                    "Uzupełnij wszystkie dane klienta.",
                    "OK");

                return;
            }

            string telefon = TelefonEntry.Text.Trim();

            if (telefon.Length != 9 ||
                !telefon.All(char.IsDigit))
            {
                await DisplayAlertAsync(
                    "Błąd",
                    "Numer telefonu musi zawierać 9 cyfr.",
                    "OK");

                return;
            }

            string email = EmailEntry.Text.Trim();

            if (!email.Contains("@") ||
                !email.Contains("."))
            {
                await DisplayAlertAsync(
                    "Błąd",
                    "Podaj poprawny adres e-mail.",
                    "OK");

                return;
            }

            DateTime odbior =
                DataOdbioru.Date ?? DateTime.Today;

            DateTime zwrot =
                DataZwrotu.Date ?? odbior.AddDays(1);

            ObliczKoszt();

            if (liczbaDni <= 0 ||
                odbior.Date < DateTime.Today)
            {
                await DisplayAlertAsync(
                    "Błąd",
                    "Wybierz poprawny termin wypożyczenia.",
                    "OK");

                return;
            }

            ZatwierdzButton.IsEnabled = false;

            try
            {
                bool dostepny =
                    await App.Baza.CzyTerminDostepny(
                        samochod.Id, odbior, zwrot);

                if (!dostepny)
                {
                    await DisplayAlertAsync(
                        "Termin niedostępny",
                        "Samochód jest już zarezerwowany " +
                        "w wybranym terminie. Wybierz inne daty.",
                        "OK");

                    return;
                }

                bool potwierdzenie = await DisplayAlertAsync(
                    "Potwierdzenie rezerwacji",
                    samochod.Marka + " " + samochod.Model +
                    "\nTermin: " +
                    odbior.ToString("dd.MM.yyyy") + " - " +
                    zwrot.ToString("dd.MM.yyyy") +
                    "\nKoszt: " + koszt.ToString("N2") + " zł",
                    "Potwierdź",
                    "Anuluj");

                if (!potwierdzenie)
                    return;

                Klient klient = new Klient
                {
                    Imie = ImieEntry.Text.Trim(),
                    Nazwisko = NazwiskoEntry.Text.Trim(),
                    Telefon = telefon,
                    Email = email
                };

                Wypozyczenie wypozyczenie = new Wypozyczenie
                {
                    SamochodId = samochod.Id,
                    DataOd = odbior,
                    DataDo = zwrot,
                    Koszt = koszt,
                    Status = "Aktywne"
                };

                await App.Baza.DodajWypozyczenie(
                    klient, wypozyczenie);

                await DisplayAlertAsync(
                    "Sukces",
                    "Rezerwacja została zapisana.",
                    "OK");

                await Navigation.PopToRootAsync();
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
                ZatwierdzButton.IsEnabled = true;
            }
        }
    }
}