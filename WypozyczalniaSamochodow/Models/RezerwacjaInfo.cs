namespace WypozyczalniaSamochodow.Models
{
    public class RezerwacjaInfo
    {
        public int Id { get; set; }
        public string Samochod { get; set; } = "";
        public string Zdjecie { get; set; } = "";
        public string Klient { get; set; } = "";
        public string Telefon { get; set; } = "";
        public DateTime DataOd { get; set; }
        public DateTime DataDo { get; set; }
        public double Koszt { get; set; }
        public string Status { get; set; } = "";

        public bool Aktywne
        {
            get { return Status == "Aktywne"; }
        }
    }
}