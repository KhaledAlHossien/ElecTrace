using Application_Contract.DTOs.PriceTier;
using Application_Contract.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.Features.PriceTier.Queries.Search
{
  public class GetPriceTierByNameQueryHandler
      : IRequestHandler<GetPriceTierByNameQuery, IEnumerable<PriceTierResponseDto>>
  {
    private readonly IPriceTierService _priceTierService;
    private readonly IMapper _mapper;

    public GetPriceTierByNameQueryHandler(
        IPriceTierService priceTierService,
        IMapper mapper)
    {
      _priceTierService = priceTierService;
      _mapper = mapper;
    }

    public async Task<IEnumerable<PriceTierResponseDto>> Handle(
        GetPriceTierByNameQuery request,
        CancellationToken cancellationToken)
    {
      var priceTiers = await _priceTierService.GetByNameAsync(request.Name);

      return _mapper.Map<IEnumerable<PriceTierResponseDto>>(priceTiers);
    }
  }
}