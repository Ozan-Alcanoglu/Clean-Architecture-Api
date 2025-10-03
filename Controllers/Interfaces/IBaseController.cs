using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;


namespace BackendServiceHub.Controllers.Interfaces
{
    public interface IBaseController<T> where T : class
    {
        Task<T> GetByIdAsync(int id);
        Task<IActionResult> DeleteAsync(int id);
    }
}
        