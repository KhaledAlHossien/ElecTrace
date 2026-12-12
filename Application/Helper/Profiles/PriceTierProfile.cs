using Application_Contract.DTOs.PriceTier;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Application_Contract.DTOs.Department;
using Application_Contract.DTOs.User;
using AutoMapper;
using System;
using System.Collections.Generic;

namespace Application.Helper.Profiles
{
  public class PriceTierProfile : Profile
  {
    public PriceTierProfile()
    {
      CreateMap<CreatePriceTierRequestDto, PriceTier>();
      CreateMap<PriceTier, PriceTierResponseDto>().ReverseMap();
      CreateMap<UpdatePriceTierRequestDto, PriceTier>()
        .ForMember(dest => dest.Price, opt => opt.Condition(src => src.Price >= 0))
        .ForMember(dest => dest.Name, opt => opt.Condition(src => src.Name != null));
    }
  }
}
