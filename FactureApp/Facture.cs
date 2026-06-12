using System;

namespace FactureApp
{
    public class Facture
    {
        public int Id { get; set; }
        public string Numero { get; set; }
        public DateTime Date { get; set; }
        public decimal Montant { get; set; }
        public string Devise { get; set; }
        public string DelaiPaiement { get; set; }
        public string MoyenPaiement { get; set; }
        public string Observation { get; set; }
    }
}
