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
    public class TicketController : ControllerBase
    {
        private readonly ITicketService _ticketService;
        private readonly ILogger<TicketController> _logger;
        public TicketController(ITicketService ticketService, ILogger<TicketController> logger)
        {
            _ticketService = ticketService;
            _logger = logger;
        }

        [HttpGet("paid")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<TicketDTO>>> Get(string? sort)
        {
            return Ok(await _ticketService.Get(sort));
        }

        [HttpGet("draft")]
        //[Authorize(Roles = "Buyer")]
        public async Task<ActionResult<IEnumerable<TicketDTO>>> GetDraft(string? sort)
        {
            return Ok(await _ticketService.GetDraft(sort));
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<TicketDTO>> GetById(int id)
        {
            try
            {
                return Ok(await _ticketService.GetById(id));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        //[Authorize(Roles ="Buyer")]
        public async Task<ActionResult> Add(TicketCreateDTO ticket)
        {
            try
            {
                await _ticketService.Add(ticket);
                _logger.LogInformation($"Added ticket ({ticket.BuyerId}, {ticket.GiftId})");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex + $" Add ticket ({ticket.BuyerId}, {ticket.GiftId}) failed");
                return BadRequest();
            }
        }

        [HttpPut()]
        public async Task<ActionResult> Update(TicketDTO ticket)
        {
            try
            {
                await _ticketService.Update(ticket);
                _logger.LogInformation($"Updated ticket ({ticket.Id})");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError($"{ex}\nUpdate ticket ({ticket.Id}) failed");
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        //[Authorize(Roles = "Buyer")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _ticketService.Delete(id);
                _logger.LogInformation($"ticket {id} deleted");
                return Ok();
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogError($"{ex}\nDelete ticket {id} failed");
                return NotFound();
            }
        }
    }
}