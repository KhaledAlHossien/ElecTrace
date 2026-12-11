using Application.Features.MeterReading.Command.Cerate;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.MeterReading.Command.Comparison
{
  public class ComparisonMeterReadingCommandValidator : AbstractValidator<ComparisonMeterReadingCommand>
  {
    public ComparisonMeterReadingCommandValidator()
    {
      RuleFor(x => x.fMonth)
          .IsInEnum().WithMessage("Invalid first month value.");

      RuleFor(x => x.sMonth)
          .IsInEnum().WithMessage("Invalid second month value.");
    }
  }
}