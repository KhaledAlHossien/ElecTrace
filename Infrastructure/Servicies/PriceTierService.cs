
using Application_Contract.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Servicies
{
  public class PriceTierService : IPriceTierService
  {
    private readonly DataContext _context;

    public PriceTierService(DataContext context)
    {
      _context = context;
    }

    public async Task<PriceTier> CreateAsync(PriceTier priceTier)
    {
      await _context.PriceTiers.AddAsync(priceTier);
      await _context.SaveChangesAsync();

      return priceTier;
    }

    public async Task<PriceTier?> GetByIdAsync(int id)
    {
      return await _context.PriceTiers
          .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<PriceTier>> GetByNameAsync(string name)
    {
      if (string.IsNullOrWhiteSpace(name))
      {
        return await _context.PriceTiers
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .Take(25)
            .ToListAsync();
      }

      var normalizedName = name.Trim().ToLower();

      return await _context.PriceTiers
          .AsNoTracking()
          .Where(p => p.Name.ToLower().Contains(normalizedName))
          .OrderBy(p => p.Name)
          .Take(25)
          .ToListAsync();
    }

    public async Task<IEnumerable<PriceTier>> GetAllAsync()
    {
      return await _context.PriceTiers
          .AsNoTracking()
          .OrderBy(p => p.Name)
          .ToListAsync();
    }

    public async Task UpdateAsync(PriceTier priceTier)
    {
      _context.PriceTiers.Update(priceTier);
      await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
      var priceTier = await _context.PriceTiers.FindAsync(id);

      if (priceTier == null)
        throw new KeyNotFoundException("شريحة السعر غير موجودة");

      _context.PriceTiers.Remove(priceTier);
      await _context.SaveChangesAsync();

      return true;
    }
  }
}
