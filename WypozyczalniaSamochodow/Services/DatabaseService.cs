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
    }
}