using Microsoft.AspNetCore.Mvc;
using PharmacyApi.Models;
using PharmacyApi.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmacyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicinesController : ControllerBase
    {
        private readonly JsonMedicineRepository _repo;

        public MedicinesController(JsonMedicineRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<List<Medicine>>> Get([FromQuery] string? search)
        {
            var items = await _repo.GetAllAsync(search);
            return Ok(items);
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] Medicine model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _repo.AddAsync(model);
            return CreatedAtAction(nameof(Get), new { id = model.Id }, model);
        }
    }
}
