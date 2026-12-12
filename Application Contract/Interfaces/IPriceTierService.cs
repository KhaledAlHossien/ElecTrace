using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Contract.Interfaces
{
  public interface IPriceTierService
  {
    Task<PriceTier> CreateAsync(PriceTier priceTier);
    Task<PriceTier?> GetByIdAsync(int id);
    Task<IEnumerable<PriceTier>> GetByNameAsync(string name);
    Task<IEnumerable<PriceTier>> GetAllAsync();
    Task UpdateAsync(PriceTier priceTier);
    Task<bool> DeleteAsync(int id);
  }
}
