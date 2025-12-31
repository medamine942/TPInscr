namespace Basee.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }

        public string Password { get; set; }
        public string Confirmpass { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public int Tenttive { get; set; }
        public Boolean Bloque { get; set; }

    
}
}
