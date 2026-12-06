using SQLite;
using System;

namespace WypozyczalniaSamochodow.Models
{
    public class Wypozyczenie
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int SamochodId { get; set; }
        public int KlientId { get; set; }

        public DateTime DataOd { get; set; }
        public DateTime DataDo { get; set; }

        public double Koszt { get; set; }
        public string Status { get; set; } = "Aktywne";
    }
}