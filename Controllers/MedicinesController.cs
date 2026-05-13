using Microsoft.AspNetCore.Mvc;
using PharmacyApp.Data;
using PharmacyApp.Models;

namespace PharmacyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicinesController : ControllerBase
    {
        private readonly JsonDataStore _store;

        public MedicinesController(JsonDataStore store) => _store = store;

        // GET api/medicines?search=para
        [HttpGet]
        public IActionResult GetAll([FromQuery] string? search)
        {
            var medicines = _store.GetMedicines();
            if (!string.IsNullOrWhiteSpace(search))
                medicines = medicines
                    .Where(m => m.FullName.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            return Ok(medicines);
        }

        // GET api/medicines/{id}
        [HttpGet("{id}")]
        public IActionResult Get(string id)
        {
            var medicine = _store.GetMedicine(id);
            return medicine is null ? NotFound() : Ok(medicine);
        }

        // POST api/medicines
        [HttpPost]
        public IActionResult Create([FromBody] Medicine medicine)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = _store.AddMedicine(medicine);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        // PUT api/medicines/{id}
        [HttpPut("{id}")]
        public IActionResult Update(string id, [FromBody] Medicine medicine)
        {
            var updated = _store.UpdateMedicine(id, medicine);
            return updated is null ? NotFound() : Ok(updated);
        }

        // DELETE api/medicines/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            return _store.DeleteMedicine(id) ? NoContent() : NotFound();
        }
    }
}
