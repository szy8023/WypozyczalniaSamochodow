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

        // Samochody

        public async Task<List<Samochod>> PobierzSamochody()
        {
            return await baza.Table<Samochod>().ToListAsync();
        }

        public async Task<Samochod> PobierzSamochod(int id)
        {
            return await baza.Table<Samochod>()
                .Where(s => s.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> ZapiszSamochod(Samochod samochod)
        {
            if (samochod.Id == 0)
                return await baza.InsertAsync(samochod);
            else
                return await baza.UpdateAsync(samochod);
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

        // Klienci

        public async Task<List<Klient>> PobierzKlientow()
        {
            return await baza.Table<Klient>().ToListAsync();
        }

        public async Task<Klient> PobierzKlienta(int id)
        {
            return await baza.Table<Klient>()
                .Where(k => k.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> ZapiszKlienta(Klient klient)
        {
            if (klient.Id == 0)
                return await baza.InsertAsync(klient);
            else
                return await baza.UpdateAsync(klient);
        }

        // Wypozyczenia

        public async Task<List<Wypozyczenie>> PobierzWypozyczenia()
        {
            return await baza.Table<Wypozyczenie>()
                .ToListAsync();
        }

        public async Task<int> ZapiszWypozyczenie(
            Wypozyczenie wypozyczenie)
        {
            if (wypozyczenie.Id == 0)
                return await baza.InsertAsync(wypozyczenie);
            else
                return await baza.UpdateAsync(wypozyczenie);
        }



        public async Task DodajPrzykladoweSamochody()
        {
            if (Preferences.Default.Get("SamochodyDodane", false))
                return;

            int liczba = await baza.Table<Samochod>().CountAsync();

            if (liczba > 0)
            {
                Preferences.Default.Set("SamochodyDodane", true);
                return;
            }

            List<Samochod> samochody = new List<Samochod>()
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
            Preferences.Default.Set("SamochodyDodane", true);
        }

        public async Task DodajWypozyczenie(
    Klient klient, Wypozyczenie wypozyczenie)
        {
            await baza.RunInTransactionAsync(polaczenie =>
            {
                Samochod samochod =
                    polaczenie.Find<Samochod>(
                        wypozyczenie.SamochodId);

                if (samochod == null || !samochod.Dostepny)
                {
                    throw new InvalidOperationException(
                        "Samochód niedostępny");
                }

                polaczenie.Insert(klient);

                wypozyczenie.KlientId = klient.Id;

                polaczenie.Insert(wypozyczenie);

                samochod.Dostepny = false;

                polaczenie.Update(samochod);
            });
        }

        public async Task<List<RezerwacjaInfo>> PobierzRezerwacje()
        {
            var wypozyczenia = await PobierzWypozyczenia();

            List<RezerwacjaInfo> rezerwacje =
                new List<RezerwacjaInfo>();

            foreach (var w in wypozyczenia)
            {
                var samochod = await PobierzSamochod(w.SamochodId);
                var klient = await PobierzKlienta(w.KlientId);

                if (samochod == null || klient == null)
                    continue;

                rezerwacje.Add(new RezerwacjaInfo
                {
                    Id = w.Id,
                    Samochod = samochod.Marka + " " + samochod.Model,
                    Zdjecie = samochod.Zdjecie,
                    Klient = klient.Imie + " " + klient.Nazwisko,
                    Telefon = klient.Telefon,
                    DataOd = w.DataOd,
                    DataDo = w.DataDo,
                    Koszt = w.Koszt,
                    Status = w.Status
                });
            }

            return rezerwacje
                .OrderByDescending(r => r.DataOd)
                .ToList();
        }

        public async Task ZwrocSamochod(int id)
        {
            await baza.RunInTransactionAsync(polaczenie =>
            {
                var wypozyczenie =
                    polaczenie.Find<Wypozyczenie>(id);

                if (wypozyczenie == null ||
                    wypozyczenie.Status != "Aktywne")
                {
                    throw new InvalidOperationException(
                        "Wypożyczenie nie jest aktywne.");
                }

                var samochod = polaczenie.Find<Samochod>(
                    wypozyczenie.SamochodId);

                if (samochod == null)
                {
                    throw new InvalidOperationException(
                        "Nie znaleziono samochodu.");
                }

                wypozyczenie.Status = "Zakończone";
                samochod.Dostepny = true;

                polaczenie.Update(wypozyczenie);
                polaczenie.Update(samochod);
            });
        }
    }
}