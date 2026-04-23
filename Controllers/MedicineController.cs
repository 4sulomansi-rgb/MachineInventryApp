using Microsoft.AspNetCore.Mvc;
using MedicineInventoryApp.DTOs;
using MedicineInventoryApp.Services;

namespace MedicineInventoryApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicinesController : ControllerBase
    {
        private readonly MedicineService _service;

        public MedicinesController(MedicineService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
            => Ok(await _service.GetAllAsync());

        [HttpPost]
        public async Task<IActionResult> Add(CreateMedicineDto dto)
        {
            await _service.AddAsync(dto);
            return Ok();
        }

        [HttpPost("{id}/sell")]
        public async Task<IActionResult> Sell(int id, int quantity)
        {
            var result = await _service.SellAsync(id, quantity);

            if (!result)
                return BadRequest("Insufficient stock");

            return Ok();
        }
    }
}