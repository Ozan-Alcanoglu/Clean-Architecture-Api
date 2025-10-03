using BackendServiceHub.Controllers.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using BackendServiceHub.Services.Interfaces;



namespace BackendServiceHub.Controllers.Implementations
{

    [ApiController]
    [Route("api/[controller]")]
    public class BaseController<T> : ControllerBase,IBaseController<T> where T : class
    {
        protected  readonly IBaseService<T> baseService;

        public BaseController(IBaseService<T> baseService)
        {
            this.baseService = baseService;
        }
 
 
        [HttpGet("get-by-id")]
        public async Task<T> GetByIdAsync(int id)
        {
            return await baseService.GetByIdAsync(id);
        }

        [HttpGet("delete-by-id")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}