using Application_Contract.DTOs.PriceTier;
using Application_Contract.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.Features.PriceTier.Queries.GetById
{
  public class GetPriceTierByIdQueryHandler
      : IRequestHandler<GetPriceTierByIdQuery, PriceTierResponseDto>
  {
    private readonly IPriceTierService _priceTierService;
    private readonly IMapper _mapper;

    public GetPriceTierByIdQueryHandler(
        IPriceTierService priceTierService,
        IMapper mapper)
    {
      _priceTierService = priceTierService;
      _mapper = mapper;
    }

    public async Task<PriceTierResponseDto> Handle(
        GetPriceTierByIdQuery request,
        CancellationToken cancellationToken)
    {
      var priceTier = await _priceTierService.GetByIdAsync(request.Id);

      if (priceTier == null)
        throw new KeyNotFoundException("شريحة السعر غير موجودة");

      return _mapper.Map<PriceTierResponseDto>(priceTier);
    }
  }
}