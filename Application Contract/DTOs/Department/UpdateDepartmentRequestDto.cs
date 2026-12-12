using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Contract.DTOs.Department
{
  public record UpdateDepartmentRequestDto(
      string? Name,
      decimal? ConversionFactor,
      string? MeterCode,
      decimal? Discount = null,
      bool? IsActive = null,
      int? PriceTierId = null,
      bool? IsFixed = null,
      decimal? FixedValue = null
  );
}
