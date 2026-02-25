using FinalProject.BLL.Interfaces;
using FinalProject.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Drawing;
using Microsoft.AspNetCore.Authorization;

namespace FinalProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class GiftController : ControllerBase
    {
        private readonly IGiftService _giftService;
        private readonly ILogger<GiftController> _logger;
        public GiftController(IGiftService giftService, ILogger<GiftController> logger)
        {
            _giftService = giftService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GiftDTO>>> Get(string? name, string? donorName, int? amount)
        {
            return Ok(await _giftService.Get(name, donorName, amount));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GiftDTO>> GetById(int id)
        {
            try
            {
                return Ok(await _giftService.GetById(id));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        
        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult> Add(GiftCreateDTO gift)
        {
            try
            {
                await _giftService.Add(gift);
                _logger.LogInformation($"Added gift ({gift.Name})");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError( $" Add gift ({gift.Name}) failed\n"+ ex);
                return BadRequest();
            }
        }

        [HttpPut]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult> Update(GiftDTO gift)
        {
            try
            {
                await _giftService.Update(gift);
                _logger.LogInformation($"Updated gift ({gift.Id})");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError($"{ex}\nUpdate gift ({gift.Id}) failed");
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        //[Authorize(Roles ="Admin")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _giftService.Delete(id);
                _logger.LogInformation($"gift {id} deleted");
                return Ok();
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogError($"{ex}\nDelete gift {id} failed");
                return NotFound();
            }
        }

    


    }
}