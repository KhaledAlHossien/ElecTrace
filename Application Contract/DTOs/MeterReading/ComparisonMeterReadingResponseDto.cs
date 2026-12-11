using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Contract.DTOs.MeterReading
{
  public class ComparisonMeterReadingResponseDto
  {
    public string DepartmentName { get; set; }
    public string MeterCode { get; set; }
    public decimal FConsumption { get; set; }
    public decimal SConsumption { get; set; }
    public decimal Difference { get; set; }
    public string Note { get; set; }
  }
}
