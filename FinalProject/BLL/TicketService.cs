using AutoMapper;
using FinalProject.BLL.Interfaces;
using FinalProject.DAL.Interfaces;
using FinalProject.Models;
using FinalProject.Models.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace FinalProject.BLL
{
    public class TicketService : ITicketService
    {
        private readonly ITicketDAL _ticketDal;
        private readonly IMapper _mapper;
        public TicketService(ITicketDAL ticketDal, IMapper mapper)
        {
            _ticketDal = ticketDal;
            _mapper = mapper;
        }

        public async Task<List<TicketDTO>> Get(string? sort)
        {
            var tickets = await _ticketDal.Get(sort);
            return _mapper.Map<List<TicketDTO>>(tickets);
        }
        public async Task<List<TicketDTO>> GetDraft(string? sort)
        {
            var tickets = await _ticketDal.GetDraft(sort);
            return _mapper.Map<List<TicketDTO>>(tickets);
        }


        public async Task<TicketDTO> GetById(int id)
        {
            var t = await _ticketDal.GetById(id);
            if (t == null)
                throw new KeyNotFoundException();
            return _mapper.Map<TicketDTO>(t);
        }

        public async Task Delete(int id)
        {
            await _ticketDal.Delete(id);
        }

        public async Task Add(TicketCreateDTO ticketDTO)
        {
            var ticket = _mapper.Map<Ticket>(ticketDTO);
            await _ticketDal.Add(ticket);
        }

        public async Task Update(TicketDTO ticketDTO)
        {
            var ticket = _mapper.Map<Ticket>(ticketDTO);
            await _ticketDal.Update(ticket);
        }
    }
}
