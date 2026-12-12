using Application.Features.MeterReading.Command.Cerate;
using Application_Contract.DTOs.MeterReading;
using Application_Contract.Interfaces;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Application.Features.MeterReading.Command.DataMaintenance
{
  public class DataMaintenanceCommandHandler : IRequestHandler<DataMaintenanceCommand, bool>
  {
    private readonly IMeterReadingService _meterReadingService;

    public DataMaintenanceCommandHandler(
        IMeterReadingService meterReadingService)
    {
      _meterReadingService = meterReadingService;
    }

    public async Task<bool> Handle(
    DataMaintenanceCommand request,
    CancellationToken cancellationToken)
    {
      var meterReadings = await _meterReadingService
          .GetByMonthAndYearAsync(request.Month, request.Year);

      if (meterReadings == null || !meterReadings.Any())
        return false;

      foreach (var meterReading in meterReadings)
      {
        var department = meterReading.Department;

        if (department == null)
          throw new InvalidOperationException(
              $"القسم غير موجود للقراءة رقم {meterReading.Id}");

        if (department.PriceTier == null)
          throw new InvalidOperationException(
              $"القسم {department.Name} غير مرتبط بشريحة سعر.");

        meterReading.CalculateTotalCost(
            department.PriceTier.Price,
            department.Discount,
            department.ConversionFactor);
      }

      await _meterReadingService.UpdateRangeAsync(meterReadings);

      return true;
    }
  }
}
