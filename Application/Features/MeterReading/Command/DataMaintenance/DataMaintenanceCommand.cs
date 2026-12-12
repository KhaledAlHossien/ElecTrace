using Application_Contract.DTOs.MeterReading;
using Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.MeterReading.Command.DataMaintenance
{
  public record DataMaintenanceCommand(Months Month, int Year) : IRequest<bool>;
}
