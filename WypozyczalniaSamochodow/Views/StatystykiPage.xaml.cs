namespace WypozyczalniaSamochodow.Views
{
    public partial class StatystykiPage : ContentPage
    {
        public StatystykiPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await App.Baza.UtworzTabele();

            await App.Baza.AktualizujDostepnosc();

            var samochody =
                await App.Baza.PobierzSamochody();

            var klienci =
                await App.Baza.PobierzKlientow();

            var rezerwacje =
                await App.Baza.PobierzWypozyczenia();

            DateTime dzisiaj = DateTime.Today;

            SamochodyLabel.Text =
                samochody.Count.ToString();

            DostepneLabel.Text =
                samochody.Count(s => s.Dostepny)
                .ToString();

            WypozyczoneLabel.Text =
                samochody.Count(s => !s.Dostepny)
                .ToString();

            RezerwacjeLabel.Text =
                rezerwacje.Count.ToString();

            ZaplanowaneLabel.Text = rezerwacje
                .Count(r =>
                    r.Status != "Zakończone" &&
                    r.DataOd.Date > dzisiaj)
                .ToString();

            AktywneLabel.Text = rezerwacje
                .Count(r =>
                    r.Status != "Zakończone" &&
                    r.DataOd.Date <= dzisiaj &&
                    r.DataDo.Date > dzisiaj)
                .ToString();

            OczekujaceLabel.Text = rezerwacje
                .Count(r =>
                    r.Status != "Zakończone" &&
                    r.DataDo.Date <= dzisiaj)
                .ToString();

            ZakonczoneLabel.Text = rezerwacje
                .Count(r => r.Status == "Zakończone")
                .ToString();

            KlienciLabel.Text =
                klienci.Count.ToString();

            double przychod = rezerwacje
                .Where(r => r.Status == "Zakończone")
                .Sum(r => r.Koszt);

            PrzychodLabel.Text =
                przychod.ToString("N2") + " zł";
        }
    }
}