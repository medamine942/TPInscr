using Basee.Models;
using Basee.ViewModel;
using System.Security.Cryptography;
using System.Text;

namespace Basee.Mappers
{
    public static class RegistrationMapper
    {
        public static Registration ToEntity(registrationVM vm)
        {
            return new Registration
            {
                Login = vm.Login,
                Password = HashPassword(vm.Password),
                Nom = vm.Nom,
                Prenom = vm.Prenom,
                Tentative = 0,
                Bloque = false
            };
        }

        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
