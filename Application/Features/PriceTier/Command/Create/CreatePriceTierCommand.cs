
using Application_Contract.DTOs.PriceTier;
using MediatR;

namespace Application.Features.PriceTier.Command.Create
{
  public class CreatePriceTierCommand : IRequest<PriceTierResponseDto>
  {
    public CreatePriceTierRequestDto Dto { get; set; }

    public CreatePriceTierCommand(CreatePriceTierRequestDto dto)
    {
      Dto = dto;
    }
  }
}
