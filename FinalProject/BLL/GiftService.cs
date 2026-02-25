using AutoMapper;
using FinalProject.BLL.Interfaces;
using FinalProject.DAL.Interfaces;
using FinalProject.Models;
using FinalProject.Models.DTO;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;

namespace FinalProject.BLL
{
    public class GiftService : IGiftService
    {
        private readonly IGiftDAL _giftDal;
        private readonly IMapper _mapper;
        public GiftService(IGiftDAL giftDal, IMapper mapper)
        {
            _giftDal = giftDal;
            _mapper = mapper;
        }

        public async Task<List<GiftDTO>> Get(string? name, string? donorName, int? amount)
        {
            var gifts = await _giftDal.Get(name,donorName,amount);
            return _mapper.Map<List<GiftDTO>>(gifts);
        }

        public async Task<GiftDTO> GetById(int id)
        {
            var g = await _giftDal.GetById(id);
            if (g == null)
                throw new KeyNotFoundException();
            return _mapper.Map<GiftDTO>(g);
        }

        public async Task Delete(int id)
        {
            await _giftDal.Delete(id);
        }

        public async Task Add(GiftCreateDTO giftDTO)
        {
            var gift = _mapper.Map<Gift>(giftDTO);
            await _giftDal.Add(gift);
        }

        public async Task Update(GiftDTO giftDTO)
        {
            var gift = _mapper.Map<Gift>(giftDTO);
            // ensure domain id is set even if setter is private
            gift.SetId(giftDTO.Id);
            await _giftDal.Update(gift);
        }
    }
}
