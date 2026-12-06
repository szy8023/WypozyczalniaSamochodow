using SQLite;
using WypozyczalniaSamochodow.Models;

namespace WypozyczalniaSamochodow.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection baza;

        public DatabaseService()
        {
            string sciezka = Path.Combine(
                FileSystem.AppDataDirectory,
                "wypozyczalnia.db3");

            baza = new SQLiteAsyncConnection(sciezka);
        }

        public async Task UtworzTabele()
        {
            await baza.CreateTableAsync<Samochod>();
            await baza.CreateTableAsync<Klient>();
            await baza.CreateTableAsync<Wypozyczenie>();
        }

        public Task<List<Samochod>> PobierzSamochody()
        {
            return baza.Table<Samochod>().ToListAsync();
        }

        public Task<Samochod> PobierzSamochod(int id)
        {
            return baza.Table<Samochod>()
                .Where(s => s.Id == id)
                .FirstOrDefaultAsync();
        }

        public Task<int> ZapiszSamochod(Samochod samochod)
        {
            if (samochod.Id == 0)
                return baza.InsertAsync(samochod);

            return baza.UpdateAsync(samochod);
        }

        public async Task<int> UsunSamochod(Samochod samochod)
        {
            int liczba = await baza.Table<Wypozyczenie>()
                .Where(w => w.SamochodId == samochod.Id)
                .CountAsync();

            if (liczba > 0)
                return 0;

            return await baza.DeleteAsync(samochod);
        }

        public Task<List<Klient>> PobierzKlientow()
        {
            return baza.Table<Klient>().ToListAsync();
        }

        public Task<Klient> PobierzKlienta(int id)
        {
            return baza.Table<Klient>()
                .Where(k => k.Id == id)
                .FirstOrDefaultAsync();
        }

        public Task<int> ZapiszKlienta(Klient klient)
        {
            if (klient.Id == 0)
                return baza.InsertAsync(klient);

            return baza.UpdateAsync(klient);
        }

        public Task<List<Wypozyczenie>> PobierzWypozyczenia()
        {
            return baza.Table<Wypozyczenie>().ToListAsync();
        }

        public Task<int> ZapiszWypozyczenie(
            Wypozyczenie wypozyczenie)
        {
            if (wypozyczenie.Id == 0)
                return baza.InsertAsync(wypozyczenie);

            return baza.UpdateAsync(wypozyczenie);
        }

        public async Task<bool> CzyTerminDostepny(
            int samochodId, DateTime dataOd, DateTime dataDo)
        {
            if (dataDo <= dataOd)
                return false;

            int liczba = await baza.Table<Wypozyczenie>()
                .Where(w =>
                    w.SamochodId == samochodId &&
                    w.Status != "Zakończone" &&
                    w.DataOd < dataDo &&
                    w.DataDo > dataOd)
                .CountAsync();

            return liczba == 0;
        }

        public async Task AktualizujDostepnosc()
        {
            var samochody = await PobierzSamochody();

            DateTime dzisiaj = DateTime.Today;

            foreach (var samochod in samochody)
            {
                bool dostepny = await CzyTerminDostepny(
                    samochod.Id,
                    dzisiaj,
                    dzisiaj.AddDays(1));

                if (samochod.Dostepny != dostepny)
                {
                    samochod.Dostepny = dostepny;

                    await baza.UpdateAsync(samochod);
                }
            }
        }

        public async Task DodajWypozyczenie(
            Klient klient, Wypozyczenie wypozyczenie)
        {
            await baza.RunInTransactionAsync(b =>
            {
                var samochod = b.Find<Samochod>(
                    wypozyczenie.SamochodId);

                if (samochod == null)
                {
                    throw new Exception(
                        "Nie znaleziono samochodu.");
                }

                if (wypozyczenie.DataOd.Date < DateTime.Today ||
                    wypozyczenie.DataDo <= wypozyczenie.DataOd)
                {
                    throw new Exception(
                        "Nieprawidłowy termin wypożyczenia.");
                }

                int kolizje = b.Table<Wypozyczenie>()
                    .Where(w =>
                        w.SamochodId == wypozyczenie.SamochodId &&
                        w.Status != "Zakończone" &&
                        w.DataOd < wypozyczenie.DataDo &&
                        w.DataDo > wypozyczenie.DataOd)
                    .Count();

                if (kolizje > 0)
                {
                    throw new Exception(
                        "Samochód jest już zarezerwowany w tym terminie.");
                }

                b.Insert(klient);

                wypozyczenie.KlientId = klient.Id;

                b.Insert(wypozyczenie);
            });

            await AktualizujDostepnosc();
        }

        public async Task<List<RezerwacjaInfo>> PobierzRezerwacje()
        {
            var wypozyczenia = await PobierzWypozyczenia();

            List<RezerwacjaInfo> rezerwacje =
                new List<RezerwacjaInfo>();

            foreach (var wypozyczenie in wypozyczenia)
            {
                var samochod = await PobierzSamochod(
                    wypozyczenie.SamochodId);

                var klient = await PobierzKlienta(
                    wypozyczenie.KlientId);

                if (samochod == null || klient == null)
                    continue;

                rezerwacje.Add(new RezerwacjaInfo
                {
                    Id = wypozyczenie.Id,

                    Samochod = samochod.Marka + " " +
                               samochod.Model,

                    Zdjecie = samochod.Zdjecie,

                    Klient = klient.Imie + " " +
                             klient.Nazwisko,

                    Telefon = klient.Telefon,

                    DataOd = wypozyczenie.DataOd,
                    DataDo = wypozyczenie.DataDo,

                    Koszt = wypozyczenie.Koszt,
                    Status = wypozyczenie.Status
                });
            }

            return rezerwacje
                .OrderByDescending(r => r.DataOd)
                .ToList();
        }

        public async Task ZwrocSamochod(int id)
        {
            await baza.RunInTransactionAsync(b =>
            {
                var wypozyczenie = b.Find<Wypozyczenie>(id);

                if (wypozyczenie == null ||
                    wypozyczenie.Status == "Zakończone")
                {
                    throw new Exception(
                        "Nie znaleziono aktywnego wypożyczenia.");
                }

                if (wypozyczenie.DataOd.Date > DateTime.Today)
                {
                    throw new Exception(
                        "Wypożyczenie jeszcze się nie rozpoczęło.");
                }

                wypozyczenie.Status = "Zakończone";

                b.Update(wypozyczenie);
            });

            await AktualizujDostepnosc();
        }

        public async Task DodajPrzykladoweSamochody()
        {
            if (Preferences.Default.Get(
                "SamochodyDodane", false))
                return;

            int liczba = await baza.Table<Samochod>()
                .CountAsync();

            if (liczba > 0)
            {
                Preferences.Default.Set(
                    "SamochodyDodane", true);

                return;
            }

            List<Samochod> samochody = new List<Samochod>
            {
                new Samochod
                {
                    Marka = "BMW",
                    Model = "M4 Competition",
                    RokProdukcji = 2024,
                    Paliwo = "Benzyna",
                    Moc = 510,
                    SkrzyniaBiegow = "Automatyczna",
                    LiczbaMiejsc = 4,
                    Kategoria = "Sportowe",
                    CenaZaDobe = 650,
                    Zdjecie = "bmw_m4.jpg",
                    Dostepny = true
                },

                new Samochod
                {
                    Marka = "Audi",
                    Model = "RS6 Avant",
                    RokProdukcji = 2024,
                    Paliwo = "Benzyna",
                    Moc = 600,
                    SkrzyniaBiegow = "Automatyczna",
                    LiczbaMiejsc = 5,
                    Kategoria = "Sportowe",
                    CenaZaDobe = 800,
                    Zdjecie = "audi_rs6.jpg",
                    Dostepny = true
                },

                new Samochod
                {
                    Marka = "Mercedes",
                    Model = "AMG C63 S",
                    RokProdukcji = 2022,
                    Paliwo = "Benzyna",
                    Moc = 510,
                    SkrzyniaBiegow = "Automatyczna",
                    LiczbaMiejsc = 5,
                    Kategoria = "Sportowe",
                    CenaZaDobe = 700,
                    Zdjecie = "mercedes_c63.jpg",
                    Dostepny = true
                },

                new Samochod
                {
                    Marka = "Porsche",
                    Model = "911 Carrera",
                    RokProdukcji = 2024,
                    Paliwo = "Benzyna",
                    Moc = 385,
                    SkrzyniaBiegow = "Automatyczna",
                    LiczbaMiejsc = 4,
                    Kategoria = "Sportowe",
                    CenaZaDobe = 1200,
                    Zdjecie = "porsche_911.jpg",
                    Dostepny = true
                },

                new Samochod
                {
                    Marka = "Volkswagen",
                    Model = "Golf",
                    RokProdukcji = 2023,
                    Paliwo = "Benzyna",
                    Moc = 150,
                    SkrzyniaBiegow = "Manualna",
                    LiczbaMiejsc = 5,
                    Kategoria = "Osobowe",
                    CenaZaDobe = 150,
                    Zdjecie = "vw_golf.jpg",
                    Dostepny = true
                },

                new Samochod
                {
                    Marka = "Toyota",
                    Model = "Corolla",
                    RokProdukcji = 2023,
                    Paliwo = "Hybryda",
                    Moc = 140,
                    SkrzyniaBiegow = "Automatyczna",
                    LiczbaMiejsc = 5,
                    Kategoria = "Osobowe",
                    CenaZaDobe = 180,
                    Zdjecie = "toyota_corolla.jpg",
                    Dostepny = true
                }
            };

            await baza.InsertAllAsync(samochody);

            Preferences.Default.Set(
                "SamochodyDodane", true);
        }
    }
}