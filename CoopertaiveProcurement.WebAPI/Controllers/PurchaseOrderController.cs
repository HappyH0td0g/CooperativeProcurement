using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

namespace CoopertaiveProcurement.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseOrderController : ControllerBase
    {
        [HttpGet]

        public IActionResult Get()
        {
            return Ok(new string[] { });
        }

    [HttpPost]
    public IActionResult Post([FromBody] string value)
        {
            return Ok(new { Message = "Данные успешно добавлены", Value = value });
        }
    }
}
