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
    public class DonorService : IDonorService
    {
        private readonly IDonorDAL _donorDAL;
        private readonly IMapper _mapper;
        public DonorService(IDonorDAL donorDAL, IMapper mapper)
        {
            _donorDAL = donorDAL;
            _mapper = mapper;
        }

        public async Task Add(DonorCreateDTO donorDTO)
        {
            var donor = _mapper.Map<Donor>(donorDTO);
            await _donorDAL.Add(donor);
        }

        public async Task Delete(int id)
        {
            await _donorDAL.Delete(id);
        }

        public async Task<List<DonorDTO>> Get(string? email, string? phone, string? giftName)
        {
            var donors = await _donorDAL.Get(email,phone,giftName);
            return _mapper.Map<List<DonorDTO>>(donors);
        }

        public async Task<DonorDTO> GetById(int id)
        {
            var d = await _donorDAL.GetById(id);
            if (d == null) throw new KeyNotFoundException();
            return _mapper.Map<DonorDTO>(d);
        }

        public async Task Update(DonorDTO donorDTO)
        {
            var donor = _mapper.Map<Donor>(donorDTO);
            donor.SetId(donorDTO.Id);
            await _donorDAL.Update(donor);
        }
    }
}
