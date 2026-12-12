
using Application_Contract.DTOs.MeterReading;
using Application_Contract.Interfaces;
using Domain.Enums;
using MediatR;

namespace Application.Features.MeterReading.Command.Comparison
{
  public class ComparisonMeterReadingCommandHandler
      : IRequestHandler<ComparisonMeterReadingCommand,
          List<ComparisonMeterReadingResponseDto>>
  {
    private readonly IMeterReadingService _meterReadingService;
    private readonly IDepartmentService _departmentService;

    public ComparisonMeterReadingCommandHandler(
        IMeterReadingService meterReadingService,
        IDepartmentService departmentService)
    {
      _meterReadingService = meterReadingService;
      _departmentService = departmentService;
    }


    public async Task<List<ComparisonMeterReadingResponseDto>> Handle(
        ComparisonMeterReadingCommand request,
        CancellationToken cancellationToken)
    {
      var departments = await _departmentService.GetAllAsync();

      if (departments == null)
        throw new KeyNotFoundException("No Departments found.");

      departments = departments
          .Where(d => d.IsActive && !d.IsFixed)
          .ToList();

      if (!departments.Any())
        throw new KeyNotFoundException("No Departments found.");

      // تحديد التاريخ الأحدث والأقدم
      var fDate = new DateTime(request.fYear, (int)request.fMonth, 1);
      var sDate = new DateTime(request.sYear, (int)request.sMonth, 1);

      var latestDate = fDate >= sDate ? fDate : sDate;
      var oldestDate = fDate < sDate ? fDate : sDate;

      // جلب قراءات التاريخ الأحدث والأقدم
      var latestReadings = await _meterReadingService
          .GetByMonthAndYearAsync(
              (Months)latestDate.Month,
              latestDate.Year);

      var oldestReadings = await _meterReadingService
          .GetByMonthAndYearAsync(
              (Months)oldestDate.Month,
              oldestDate.Year);

      // تجميع القراءات حسب القسم
      var latestDict = latestReadings
          .GroupBy(r => r.DepartmentId)
          .ToDictionary(
              g => g.Key,
              g => g.Sum(r => r.ActualConsumption));

      var oldestDict = oldestReadings
          .GroupBy(r => r.DepartmentId)
          .ToDictionary(
              g => g.Key,
              g => g.Sum(r => r.ActualConsumption));

      var comparison = new List<ComparisonMeterReadingResponseDto>();

      foreach (var department in departments)
      {
        latestDict.TryGetValue(department.Id, out var latestConsumption);
        oldestDict.TryGetValue(department.Id, out var oldestConsumption);

        var difference = latestConsumption - oldestConsumption;

        comparison.Add(new ComparisonMeterReadingResponseDto
        {
          DepartmentName = department.Name,
          MeterCode = department.MeterCode,

          FConsumption = latestConsumption * department.ConversionFactor,
          SConsumption = oldestConsumption * department.ConversionFactor,

          Difference = difference * department.ConversionFactor,

          Note = difference > 0
                ? "ارتفاع الاستهلاك"
                : difference < 0
                    ? "انخفاض الاستهلاك"
                    : "لا يوجد تغيير"
        });
      }

      return comparison;
    }

  }
}
