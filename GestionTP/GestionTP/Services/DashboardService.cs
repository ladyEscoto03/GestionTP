using GestionTP.DTOs;

namespace GestionTP.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly HttpClient _httpClient;

        public DashboardService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public Task<IndicatorsDashboardDto> GetDashboardIndicatorsAsync()
        {
            throw new NotImplementedException();
        }
    }
}
