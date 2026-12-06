using LiftService.Api.Models;

namespace LiftService.Api.Services;

public sealed class AppInfoService(IHostEnvironment environment) : IAppInfoService
{
    public AppInfo GetInfo()
    {
        return new AppInfo("Лифт-Сервис", environment.EnvironmentName, "ЛР7");
    }
}
