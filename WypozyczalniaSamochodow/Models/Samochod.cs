using SQLite;

namespace WypozyczalniaSamochodow.Models
{
    public class Samochod
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Marka { get; set; } = "";
        public string Model { get; set; } = "";
        public int RokProdukcji { get; set; }
        public string Paliwo { get; set; } = "";
        public int Moc { get; set; }
        public string SkrzyniaBiegow { get; set; } = "";
        public int LiczbaMiejsc { get; set; }
        public string Kategoria { get; set; } = "";
        public double CenaZaDobe { get; set; }
        public string Zdjecie { get; set; } = "";
        public bool Dostepny { get; set; } = true;
    }
}