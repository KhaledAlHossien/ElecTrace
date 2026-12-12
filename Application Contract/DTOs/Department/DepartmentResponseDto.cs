using Application_Contract.DTOs.PriceTier;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Contract.DTOs.Department
{
    public record DepartmentResponseDto(int Id,string Name,decimal ConversionFactor,string MeterCode,decimal Discount,bool IsActive, int PriceTierId, PriceTierResponseDto? PriceTier, bool IsFixed,decimal FixedValue);
}
