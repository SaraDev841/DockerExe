using FinalProject.BLL.Interfaces;
using FinalProject.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Authorization;

namespace FinalProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize(Roles = "Admin")]
    public class DonorController : ControllerBase
    {
        private readonly IDonorService _donorService;
        private readonly ILogger<DonorController> _logger;
        public DonorController(IDonorService donorService, ILogger<DonorController> logger)
        {
            _donorService = donorService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DonorDTO>>> Get([FromQuery] string? email, [FromQuery] string? name, [FromQuery] string? giftName)
        {
            return Ok(await _donorService.Get(email, name, giftName));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DonorDTO>> GetById(int id)
        {
            try
            {
                return Ok(await _donorService.GetById(id));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<ActionResult> Add(DonorCreateDTO donor)
        {
            try
            {
                await _donorService.Add(donor);
                _logger.LogInformation($"Added donor ({donor.Name})");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex + $" Add donor ({donor.Name}) failed");
                return BadRequest();
            }
        }
       

        [HttpPut()]
        public async Task<ActionResult> Update(DonorDTO donor)
        {
            try
            {
                await _donorService.Update(donor);
                _logger.LogInformation($"Updated donor ({donor.Id})");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError($"{ex}\nUpdate donor ({donor.Id}) failed");
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _donorService.Delete(id);
                _logger.LogInformation($"donor {id} deleted");
                return Ok();
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogError($"{ex}\nDelete donor {id} failed");
                return NotFound();
            }
        }
    }
}
