    using AutoMapper;
using FinalProject.Models;
using FinalProject.Models.DTO;
using Microsoft.Identity.Client;
using BCrypt.Net;

namespace FinalProject
{
    public class ChineseSaleProfile:Profile
    {
        public ChineseSaleProfile()
        {
            CreateMap<RegisterDTO, User>().ForMember(u => u.HashedPassword, uc => uc.MapFrom(src => BCrypt.Net.BCrypt.HashPassword(src.Password)));
            CreateMap<GiftDTO, Gift>();
            CreateMap<TicketDTO, Ticket>();
            CreateMap<DonorDTO, Donor>();
            CreateMap<GiftCreateDTO, Gift>();
            CreateMap<TicketCreateDTO, Ticket>();
            CreateMap<DonorCreateDTO, Donor>();

            CreateMap<Gift, GiftDTO>();
            CreateMap<Ticket, TicketDTO>();
            CreateMap<Donor, DonorDTO>();
            CreateMap<User, UserDTO>();


        }
    }
}
