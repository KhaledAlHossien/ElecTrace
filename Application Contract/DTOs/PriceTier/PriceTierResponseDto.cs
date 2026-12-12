namespace Application_Contract.DTOs.PriceTier
{
  public class PriceTierResponseDto
  {
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
  }
}