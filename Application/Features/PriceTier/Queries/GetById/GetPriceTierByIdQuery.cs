
using Application_Contract.DTOs.PriceTier;
using MediatR;

namespace Application.Features.PriceTier.Queries.GetById
{
  public class GetPriceTierByIdQuery : IRequest<PriceTierResponseDto>
  {
    public int Id { get; set; }

    public GetPriceTierByIdQuery(int id)
    {
      Id = id;
    }
  }
}
