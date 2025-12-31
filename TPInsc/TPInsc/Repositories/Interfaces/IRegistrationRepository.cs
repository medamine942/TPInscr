using Basee.Models;

namespace Basee.Repositories.Interfaces
{
    public interface IRegistrationRepository
    {
        Task AddAsync(Registration entity);
        Task<IEnumerable<Registration>> GetAllAsync();
        Task<Registration?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
        
    }
}
