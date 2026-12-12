
using Application_Contract.DTOs.PriceTier;
using MediatR;

namespace Application.Features.PriceTier.Command.Update
{
  public class UpdatePriceTierCommand : IRequest<PriceTierResponseDto>
  {
    public int Id { get; set; }
    public UpdatePriceTierRequestDto Dto { get; set; }

    public UpdatePriceTierCommand(
        int id,
        UpdatePriceTierRequestDto dto)
    {
      Id = id;
      Dto = dto;
    }
  }
}
