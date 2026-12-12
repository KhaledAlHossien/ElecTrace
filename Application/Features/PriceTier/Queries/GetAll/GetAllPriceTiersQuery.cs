
using Application_Contract.DTOs.PriceTier;
using MediatR;

namespace Application.Features.PriceTier.Queries.GetAll
{
  public class GetAllPriceTiersQuery
      : IRequest<IEnumerable<PriceTierResponseDto>>
  {
  }
}
