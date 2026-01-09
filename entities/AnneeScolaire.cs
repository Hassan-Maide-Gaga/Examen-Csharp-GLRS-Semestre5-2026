namespace demo.Entities
{
    public enum Status
    {
        EnCours,
        Cloturer
    }

    public class AnneeScolaire
    {
        public string Code { get; set; } = string.Empty;
        public string Libelle { get; set; } = string.Empty;
        public Status Status { get; set; }
        
        public List<Inscription> Inscriptions { get; set; } = new List<Inscription>();

        public override string ToString()
        {
            return $"AnneeScolaire [Code={Code}, Libelle={Libelle}, Status={Status}]";
        }
    }
}