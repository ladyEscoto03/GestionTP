using GestionTP.DTOs;

namespace GestionTP.Services
{
    public interface IDashboardService
    {
        Task<IndicatorsDashboardDto> GetDashboardIndicatorsAsync();
    }
}
