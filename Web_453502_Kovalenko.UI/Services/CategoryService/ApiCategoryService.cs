using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RentEquipment.Domain.Entities;
using RentEquipment.Domain.Models;
using RentEquipment.UI.Models;

namespace RentEquipment.UI.Services.CategoryService
{
    public class ApiCategoryService : ICategoryService
    {
        private readonly HttpClient _httpClient;
        private readonly UriData _uriData;
        private readonly JsonSerializerOptions _serializerOptions;

        public ApiCategoryService(HttpClient httpClient, IOptions<UriData> uriData)
        {
            _httpClient = httpClient;
            _uriData = uriData.Value;
            _serializerOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };
        }

        // Существующий метод (GET списка)
        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            var url = $"{_uriData.ApiUri}category";
            try
            {
                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    return ResponseData<List<Category>>.Error($"Error: {response.StatusCode}");

                var data = await response.Content.ReadFromJsonAsync<ResponseData<List<Category>>>(_serializerOptions);
                return data ?? ResponseData<List<Category>>.Error("Пустой ответ");
            }
            catch (Exception ex)
            {
                return ResponseData<List<Category>>.Error($"Ошибка: {ex.Message}");
            }
        }

        // Новый метод (GET по Id)
        public async Task<ResponseData<Category>> GetCategoryByIdAsync(int id)
        {
            var url = $"{_uriData.ApiUri}category/{id}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return ResponseData<Category>.Error($"Error: {response.StatusCode}");

            var data = await response.Content.ReadFromJsonAsync<ResponseData<Category>>(_serializerOptions);
            return data ?? ResponseData<Category>.Error("Пустой ответ");
        }

        // Новый метод (POST)
        public async Task<ResponseData<Category>> CreateCategoryAsync(Category category)
        {
            var url = $"{_uriData.ApiUri}category";
            var json = JsonSerializer.Serialize(category, _serializerOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
                return ResponseData<Category>.Error($"Ошибка создания: {response.StatusCode}");

            var data = await response.Content.ReadFromJsonAsync<ResponseData<Category>>(_serializerOptions);
            return data ?? ResponseData<Category>.Error("Пустой ответ");
        }

        // Новый метод (PUT)
        public async Task<ResponseData<Category>> UpdateCategoryAsync(int id, Category category)
        {
            var url = $"{_uriData.ApiUri}category/{id}";
            var json = JsonSerializer.Serialize(category, _serializerOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync(url, content);

            if (!response.IsSuccessStatusCode)
                return ResponseData<Category>.Error($"Ошибка обновления: {response.StatusCode}");

            var data = await response.Content.ReadFromJsonAsync<ResponseData<Category>>(_serializerOptions);
            return data ?? ResponseData<Category>.Error("Пустой ответ");
        }

        // Новый метод (DELETE)
        public async Task<ResponseData<Category>> DeleteCategoryAsync(int id)
        {
            var url = $"{_uriData.ApiUri}category/{id}";
            var response = await _httpClient.DeleteAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                return ResponseData<Category>.Error($"Ошибка удаления: {err}");
            }

            return ResponseData<Category>.Success(new Category());
        }
    }
}

/*
using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using RentEquipment.Domain.Entities;
using RentEquipment.Domain.Models;
using RentEquipment.UI.Models;

namespace RentEquipment.UI.Services.CategoryService
{
    /// <summary>
    /// Сервис категорий, работающий через REST API проекта RentEquipment.API
    /// </summary>
    public class ApiCategoryService : ICategoryService
    {
        private readonly HttpClient _httpClient;
        private readonly UriData _uriData;

        public ApiCategoryService(HttpClient httpClient, IOptions<UriData> uriData)
        {
            _httpClient = httpClient;
            _uriData = uriData.Value;
        }

        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            var url = $"{_uriData.ApiUri}categories";

            try
            {
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    //return ResponseData<List<Category>>.Error($"Данные не получены от сервера. Error: {response.StatusCode}");
                    return ResponseData<List<Category>>.Error($"Данные не получены от сервера. URL={url} | Status={response.StatusCode}");
                }

                var data = await response.Content
                    .ReadFromJsonAsync<ResponseData<List<Category>>>();

                return data ?? ResponseData<List<Category>>
                    .Error("Пустой ответ от сервера");
            }
            catch (Exception ex)
            {
                return ResponseData<List<Category>>
                    .Error($"Ошибка обращения к API: {ex.Message}");
            }
        }
    }
}
*/