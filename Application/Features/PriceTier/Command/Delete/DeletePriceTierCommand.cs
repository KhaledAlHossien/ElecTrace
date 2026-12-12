
using MediatR;

namespace Application.Features.PriceTier.Command.Delete
{
  public class DeletePriceTierCommand : IRequest<Unit>
  {
    public int Id { get; set; }

    public DeletePriceTierCommand(int id)
    {
      Id = id;
    }
  }
}
