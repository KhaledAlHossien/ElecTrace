using Application_Contract.DTOs.PriceTier;
using Application_Contract.Interfaces;
using AutoMapper;
using MediatR;
using PriceTierEntity = Domain.Entities.PriceTier;

namespace Application.Features.PriceTier.Command.Create
{
  public class CreatePriceTierCommandHandler
      : IRequestHandler<CreatePriceTierCommand, PriceTierResponseDto>
  {
    private readonly IPriceTierService _priceTierService;
    private readonly IMapper _mapper;

    public CreatePriceTierCommandHandler(
        IPriceTierService priceTierService,
        IMapper mapper)
    {
      _priceTierService = priceTierService;
      _mapper = mapper;
    }

    public async Task<PriceTierResponseDto> Handle(
        CreatePriceTierCommand request,
        CancellationToken cancellationToken)
    {
      var priceTier = _mapper.Map<PriceTierEntity>(request.Dto);

      await _priceTierService.CreateAsync(priceTier);

      return _mapper.Map<PriceTierResponseDto>(priceTier);
    }
  }
}