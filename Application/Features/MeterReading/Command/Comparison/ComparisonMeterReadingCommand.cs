using Application_Contract.DTOs.MeterReading;
using Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.MeterReading.Command.Comparison
{
  public record ComparisonMeterReadingCommand(Months fMonth , int fYear , Months sMonth , int sYear) : IRequest<List<ComparisonMeterReadingResponseDto>>;

}
