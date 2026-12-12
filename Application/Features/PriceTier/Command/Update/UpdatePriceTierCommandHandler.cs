using Application_Contract.DTOs.PriceTier;
using Application_Contract.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.Features.PriceTier.Command.Update
{
  public class UpdatePriceTierCommandHandler
      : IRequestHandler<UpdatePriceTierCommand, PriceTierResponseDto>
  {
    private readonly IPriceTierService _priceTierService;
    private readonly IMapper _mapper;

    public UpdatePriceTierCommandHandler(
        IPriceTierService priceTierService,
        IMapper mapper)
    {
      _priceTierService = priceTierService;
      _mapper = mapper;
    }

    public async Task<PriceTierResponseDto> Handle(
        UpdatePriceTierCommand request,
        CancellationToken cancellationToken)
    {
      var priceTier = await _priceTierService.GetByIdAsync(request.Id);

      if (priceTier == null)
        throw new KeyNotFoundException("شريحة السعر غير موجودة");

      _mapper.Map(request.Dto, priceTier);

      await _priceTierService.UpdateAsync(priceTier);

      return _mapper.Map<PriceTierResponseDto>(priceTier);
    }
  }
}