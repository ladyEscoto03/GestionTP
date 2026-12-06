using GestionTP.DTOs;

namespace GestionTP.Services
{
    public class TaskService : ITaskService
    {
        private readonly HttpClient _httpClient;

        public TaskService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> CreateTaskAsync(CreateTask dto)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/Task", dto);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteTaskAsync(int? id)
        {
            var response = await _httpClient.DeleteAsync($"/api/Task/{id}");

            return response.IsSuccessStatusCode;
        }

        public async Task<GetTasksDto?> GetTaskByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"/api/Task/{id}");
            return await response.Content.ReadFromJsonAsync<GetTasksDto>();
        }

        public async Task<List<GetTasksDto>> GetTasksAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<List<GetTasksDto>>("api/Task");

            return response;
        }

        public Task<List<GetTasksDto>> GetTasksByProjectIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateTaskAsync(int id, UpdateTaskDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Task/{id}", dto);

            return response.IsSuccessStatusCode;
        }
    }
}
