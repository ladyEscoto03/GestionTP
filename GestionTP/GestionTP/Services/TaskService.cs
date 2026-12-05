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

        public Task<bool> DeleteTaskAsync(int? id)
        {
            throw new NotImplementedException();
        }

        public Task<GetTasksDto?> GetTaskByIdAsync(int id)
        {
            throw new NotImplementedException();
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
