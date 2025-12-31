namespace Basee.Models
{
    public class Registration
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public int Tentative { get; set; }
        public bool Bloque { get; set; }
    }
}
 