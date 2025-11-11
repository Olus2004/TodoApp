using System.Net.Http.Json;
using TodoAppFrontend.Models;

namespace TodoAppFrontend.Services;

public class TodoService
{
    private readonly HttpClient _httpClient;

    public TodoService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<TodoTask>> GetTodosAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<TodoTask>>("api/TodoTasks");
            return response ?? new List<TodoTask>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching todos: {ex.Message}");
            return new List<TodoTask>();
        }
    }

    public async Task<TodoTask?> GetTodoByIdAsync(int id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<TodoTask>($"api/TodoTasks/{id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching todo: {ex.Message}");
            return null;
        }
    }

    public async Task<TodoTask?> CreateTodoAsync(TodoTask todoTask)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/TodoTasks", todoTask);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<TodoTask>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating todo: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> UpdateTodoAsync(int id, TodoTask todoTask)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/TodoTasks/{id}", todoTask);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating todo: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> DeleteTodoAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/TodoTasks/{id}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting todo: {ex.Message}");
            return false;
        }
    }
}

