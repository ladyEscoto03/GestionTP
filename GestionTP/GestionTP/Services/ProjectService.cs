using GestionTP.DTOs;
using GestionTP.Models;

namespace GestionTP.Services
{
    public class ProjectService : IProjectService
    {
        private readonly HttpClient _httpClient;

        public ProjectService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> CreateProjectAsync(CreatedProjectDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/Project", dto);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DisableProjectAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"/api/Project/{id}");

            return response.IsSuccessStatusCode;
        }

        public async Task<GetProjectsDto?> GetProjectByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"/api/Project/{id}");
            return await response.Content.ReadFromJsonAsync<GetProjectsDto>();
        }

        public async Task<List<GetProjectsDto>> GetProjectsAsync()
        {
            var response = await _httpClient
            .GetFromJsonAsync<List<GetProjectsDto>>("api/Project");

            return response;
        }

        public async Task<List<GetTasksDto>> GetTasksByProjectIdAsync(int id)
        {
            var response = await _httpClient.GetFromJsonAsync<List<GetTasksDto>>($"api/Project/tasksByProjectId/{id}");

            return response ?? new List<GetTasksDto>();
        }

        public async Task<bool> UpdateProjectAsync(int id, UpdateProjectDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Project/{id}", dto);

            return response.IsSuccessStatusCode;
        }
    }
}
