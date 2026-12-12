using Application_Contract.Interfaces;
using MediatR;

namespace Application.Features.PriceTier.Command.Delete
{
  public class DeletePriceTierCommandHandler
      : IRequestHandler<DeletePriceTierCommand, Unit>
  {
    private readonly IPriceTierService _priceTierService;

    public DeletePriceTierCommandHandler(
        IPriceTierService priceTierService)
    {
      _priceTierService = priceTierService;
    }

    public async Task<Unit> Handle(
        DeletePriceTierCommand request,
        CancellationToken cancellationToken)
    {
      await _priceTierService.DeleteAsync(request.Id);

      return Unit.Value;
    }
  }
}