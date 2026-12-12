namespace Application_Contract.DTOs.PriceTier
{
  public class UpdatePriceTierRequestDto
  {
    public required string Name { get; set; }
    public decimal Price { get; set; }
  }
}