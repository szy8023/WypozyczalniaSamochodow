namespace WypozyczalniaSamochodow.Models
{
    public class RezerwacjaInfo
    {
        public int Id { get; set; }

        public string Samochod { get; set; } = "";
        public string Zdjecie { get; set; } = "";
        public string Klient { get; set; } = "";
        public string Telefon { get; set; } = "";
        public string Status { get; set; } = "";

        public DateTime DataOd { get; set; }
        public DateTime DataDo { get; set; }

        public double Koszt { get; set; }

        public string StatusWyswietlany
        {
            get
            {
                if (Status == "Zakończone")
                    return "Zakończone";

                if (DataOd.Date > DateTime.Today)
                    return "Zaplanowane";

                if (DataDo.Date <= DateTime.Today)
                    return "Oczekuje na zwrot";

                return "Aktywne";
            }
        }

        public bool Aktywne
        {
            get
            {
                return Status != "Zakończone" &&
                       DataOd.Date <= DateTime.Today;
            }
        }
    }
}