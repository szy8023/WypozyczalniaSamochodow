using WypozyczalniaSamochodow.Models;

namespace WypozyczalniaSamochodow.Views
{
    public partial class EdycjaSamochoduPage : ContentPage
    {
        private Samochod samochod;

        public EdycjaSamochoduPage(Samochod wybranySamochod)
        {
            InitializeComponent();

            samochod = wybranySamochod;

            if (samochod.Id == 0)
            {
                Title = "Dodawanie";
                Naglowek.Text = "Dodaj samochód";

                PaliwoPicker.SelectedIndex = 0;
                SkrzyniaPicker.SelectedIndex = 0;
                KategoriaPicker.SelectedIndex = 0;
            }
            else
            {
                Title = "Edycja";
                Naglowek.Text = "Edytuj samochód";

                MarkaEntry.Text = samochod.Marka;
                ModelEntry.Text = samochod.Model;

                RokEntry.Text =
                    samochod.RokProdukcji.ToString();

                MocEntry.Text =
                    samochod.Moc.ToString();

                MiejscaEntry.Text =
                    samochod.LiczbaMiejsc.ToString();

                CenaEntry.Text =
                    samochod.CenaZaDobe.ToString();

                PaliwoPicker.SelectedItem =
                    samochod.Paliwo;

                SkrzyniaPicker.SelectedItem =
                    samochod.SkrzyniaBiegow;

                KategoriaPicker.SelectedItem =
                    samochod.Kategoria;

                ZdjecieEntry.Text = samochod.Zdjecie;
            }
        }

        private async void Zapisz_Clicked(
            object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MarkaEntry.Text) ||
                string.IsNullOrWhiteSpace(ModelEntry.Text))
            {
                await DisplayAlertAsync(
                    "Błąd",
                    "Podaj markę i model samochodu.",
                    "OK");

                return;
            }

            if (!int.TryParse(RokEntry.Text, out int rok) ||
                rok < 1900 ||
                rok > DateTime.Today.Year + 1)
            {
                await DisplayAlertAsync(
                    "Błąd",
                    "Podaj poprawny rok produkcji.",
                    "OK");

                return;
            }

            if (!int.TryParse(MocEntry.Text, out int moc) ||
                moc <= 0)
            {
                await DisplayAlertAsync(
                    "Błąd",
                    "Podaj poprawną moc silnika.",
                    "OK");

                return;
            }

            if (!int.TryParse(MiejscaEntry.Text, out int miejsca) ||
                miejsca <= 0)
            {
                await DisplayAlertAsync(
                    "Błąd",
                    "Podaj poprawną liczbę miejsc.",
                    "OK");

                return;
            }

            if (!double.TryParse(CenaEntry.Text, out double cena) ||
                !double.IsFinite(cena) ||
                cena <= 0)
            {
                await DisplayAlertAsync(
                    "Błąd",
                    "Podaj poprawną cenę.",
                    "OK");

                return;
            }

            if (PaliwoPicker.SelectedItem == null ||
                SkrzyniaPicker.SelectedItem == null ||
                KategoriaPicker.SelectedItem == null)
            {
                await DisplayAlertAsync(
                    "Błąd",
                    "Wybierz wszystkie parametry.",
                    "OK");

                return;
            }

            Button przycisk = (Button)sender;
            przycisk.IsEnabled = false;

            try
            {
                samochod.Marka = MarkaEntry.Text.Trim();
                samochod.Model = ModelEntry.Text.Trim();
                samochod.RokProdukcji = rok;
                samochod.Moc = moc;
                samochod.LiczbaMiejsc = miejsca;
                samochod.CenaZaDobe = cena;

                samochod.Paliwo =
                    PaliwoPicker.SelectedItem.ToString()!;

                samochod.SkrzyniaBiegow =
                    SkrzyniaPicker.SelectedItem.ToString()!;

                samochod.Kategoria =
                    KategoriaPicker.SelectedItem.ToString()!;

                samochod.Zdjecie =
                    ZdjecieEntry.Text?.Trim() ?? "";

                if (samochod.Id == 0)
                {
                    samochod.Dostepny = true;
                }

                await App.Baza.ZapiszSamochod(samochod);

                await DisplayAlertAsync(
                    "Sukces",
                    "Dane samochodu zostały zapisane.",
                    "OK");

                await Navigation.PopAsync();
            }
            catch (Exception)
            {
                await DisplayAlertAsync(
                    "Błąd",
                    "Nie udało się zapisać samochodu.",
                    "OK");
            }
            finally
            {
                przycisk.IsEnabled = true;
            }
        }
    }
}