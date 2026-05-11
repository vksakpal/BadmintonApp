using System.Globalization;
using BadmintonApp.Application.Common.Interfaces;
using BadmintonApp.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BadmintonApp.Infrastructure.Services;

public sealed class WeeklyAwardHostedService(
    IServiceScopeFactory scopeFactory,
    ILogger<WeeklyAwardHostedService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var nextRun = GetNextSunday(DateTime.UtcNow);
            logger.LogInformation("Weekly award job scheduled for {NextRun}", nextRun);
            await Task.Delay(nextRun - DateTime.UtcNow, stoppingToken);

            if (!stoppingToken.IsCancellationRequested)
                await RunWeeklyAwardsAsync(stoppingToken);
        }
    }

    private static DateTime GetNextSunday(DateTime from)
    {
        var daysUntilSunday = ((int)DayOfWeek.Sunday - (int)from.DayOfWeek + 7) % 7;
        if (daysUntilSunday == 0 && from.Hour >= 23) daysUntilSunday = 7;
        return from.Date.AddDays(daysUntilSunday).AddHours(23);
    }

    private async Task RunWeeklyAwardsAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var groupRepository = scope.ServiceProvider.GetRequiredService<IGroupRepository>();
        var awardService = scope.ServiceProvider.GetRequiredService<IPlayerAwardService>();

        var calendar = CultureInfo.CurrentCulture.Calendar;
        var lastWeek = DateTime.UtcNow.AddDays(-7);
        var weekNumber = calendar.GetWeekOfYear(lastWeek, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
        var year = lastWeek.Year;

        var groupIds = await groupRepository.GetAllGroupIdsAsync(cancellationToken);
        foreach (var groupId in groupIds)
        {
            try
            {
                await awardService.ComputeAndSavePlayerOfWeekAsync(groupId, weekNumber, year, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to compute weekly award for group {GroupId}", groupId);
            }
        }
    }
}
