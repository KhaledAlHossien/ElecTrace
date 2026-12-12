using Application_Contract.DTOs.PriceTier;
using Application_Contract.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.Features.PriceTier.Queries.GetAll
{
  public class GetAllPriceTiersQueryHandler
      : IRequestHandler<GetAllPriceTiersQuery, IEnumerable<PriceTierResponseDto>>
  {
    private readonly IPriceTierService _priceTierService;
    private readonly IMapper _mapper;

    public GetAllPriceTiersQueryHandler(
        IPriceTierService priceTierService,
        IMapper mapper)
    {
      _priceTierService = priceTierService;
      _mapper = mapper;
    }

    public async Task<IEnumerable<PriceTierResponseDto>> Handle(
        GetAllPriceTiersQuery request,
        CancellationToken cancellationToken)
    {
      var priceTiers = await _priceTierService.GetAllAsync();

      return _mapper.Map<IEnumerable<PriceTierResponseDto>>(priceTiers);
    }
  }
}