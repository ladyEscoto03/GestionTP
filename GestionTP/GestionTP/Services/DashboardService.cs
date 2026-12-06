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
        public async Task<IndicatorsDashboardDto> GetDashboardIndicatorsAsync()
        {
            var indicators = await _httpClient.GetFromJsonAsync<IndicatorsDashboardDto>( "api/Dashboard/indicators");
            return indicators;
        }
    }
}
