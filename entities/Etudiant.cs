namespace demo.Entities
{
    public class Etudiant
    {
        public string Matricule { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        
        public List<Inscription> Inscriptions { get; set; } = new List<Inscription>();

        public override string ToString()
        {
            return $"Etudiant [Matricule={Matricule}, Nom={Nom}, Prenom={Prenom}]";
        }
    }
}