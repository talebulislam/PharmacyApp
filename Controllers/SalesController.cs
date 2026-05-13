using Microsoft.AspNetCore.Mvc;
using PharmacyApp.Data;
using PharmacyApp.Models;

namespace PharmacyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        private readonly JsonDataStore _store;

        public SalesController(JsonDataStore store) => _store = store;

        // GET api/sales
        [HttpGet]
        public IActionResult GetAll() => Ok(_store.GetSales());

        // POST api/sales
        [HttpPost]
        public IActionResult RecordSale([FromBody] SaleRecord sale)
        {
            var recorded = _store.RecordSale(sale);
            if (recorded is null)
                return BadRequest(new { error = "Insufficient stock or medicine not found." });
            return CreatedAtAction(nameof(GetAll), recorded);
        }
    }
}
