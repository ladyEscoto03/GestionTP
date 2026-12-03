using WebAPI.DTOs;
namespace WebAPI.Services
{
    public interface IDashboardService
    {
        Task<IndicatorsDashboardDto> GetDashboardIndicatorsAsync();
    }
}
