using System.Collections.Generic;
using System.Threading.Tasks;

namespace BackendServiceHub.Services.Interfaces
{
    public interface IBaseService<T> where T : class
    {
        Task<T> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task DeleteAsync(int id);
    }
}