
using Application.Features.PriceTier.Command.Create;
using Application.Features.PriceTier.Command.Delete;
using Application.Features.PriceTier.Command.Update;
using Application.Features.PriceTier.Queries.GetAll;
using Application.Features.PriceTier.Queries.GetById;
using Application.Features.PriceTier.Queries.Search;
using Application_Contract.DTOs.PriceTier;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
  [ApiController]
  [Route("api/PriceTier")]
  public class PriceTierController : ControllerBase
  {
    private readonly IMediator _mediator;

    public PriceTierController(IMediator mediator)
    {
      _mediator = mediator;
    }

    [HttpPost("Create")]
    public async Task<IActionResult> Create(
        [FromBody] CreatePriceTierRequestDto dto)
    {
      var result = await _mediator.Send(
          new CreatePriceTierCommand(dto));

      return Ok(result);
    }

    [HttpPut("Update/{id}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdatePriceTierRequestDto dto)
    {
      var result = await _mediator.Send(
          new UpdatePriceTierCommand(id, dto));

      return Ok(result);
    }

    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
      await _mediator.Send(new DeletePriceTierCommand(id));

      return Ok(new
      {
        Message = "Price tier deleted successfully"
      });
    }

    [HttpGet("Get/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
      var result = await _mediator.Send(
          new GetPriceTierByIdQuery(id));

      return Ok(result);
    }

    [HttpGet("Search/{name}")]
    public async Task<IActionResult> Search(string name)
    {
      var result = await _mediator.Send(
          new GetPriceTierByNameQuery(name));

      return Ok(result);
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll()
    {
      var result = await _mediator.Send(
          new GetAllPriceTiersQuery());

      return Ok(result);
    }
  }
}
