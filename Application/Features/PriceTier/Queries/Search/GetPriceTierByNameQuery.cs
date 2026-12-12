
using Application_Contract.DTOs.PriceTier;
using MediatR;

namespace Application.Features.PriceTier.Queries.Search
{
  public class GetPriceTierByNameQuery
      : IRequest<IEnumerable<PriceTierResponseDto>>
  {
    public string Name { get; set; }

    public GetPriceTierByNameQuery(string name)
    {
      Name = name;
    }
  }
}
