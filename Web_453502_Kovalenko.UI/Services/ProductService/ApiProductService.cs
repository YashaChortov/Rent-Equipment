using RentEquipment.UI.Services.Authentication;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RentEquipment.Domain.Entities;
using RentEquipment.Domain.Models;
using RentEquipment.UI.Models;

namespace RentEquipment.UI.Services.ProductService
{
    public class ApiProductService : IProductService
    {
        private readonly HttpClient _httpClient;
        private readonly UriData _uriData;
        private readonly JsonSerializerOptions _serializerOptions;
        private readonly ITokenAccessor _tokenAccessor;

        public ApiProductService(
        HttpClient httpClient,
        IOptions<UriData> uriData,
        ITokenAccessor tokenAccessor)
            {
                _httpClient = httpClient;
                _uriData = uriData.Value;
                _tokenAccessor = tokenAccessor;

                _serializerOptions = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    PropertyNameCaseInsensitive = true
                };
            }

        // вспомогательный метод
        private async Task<HttpResponseMessage> SendAuthorizedAsync(
    HttpRequestMessage request)
        {
            // Получаем пользовательский токен.
            await _tokenAccessor.SetAuthorizationHeaderAsync(
                _httpClient, false);

            // Переносим заголовок на конкретный запрос.
            request.Headers.Authorization =
                _httpClient.DefaultRequestHeaders.Authorization;

            // Не оставляем токен в общих заголовках HttpClient.
            _httpClient.DefaultRequestHeaders.Authorization = null;

            return await _httpClient.SendAsync(request);
        }

        // ============================================================
        // GET: /api/equipment?category=...&pageNo=...
        // ============================================================
        public async Task<ResponseData<ListModel<Equipment>>> GetProductListAsync(
            string? categoryNormalizedName, int pageNo = 1)
        {
            var url = $"{_uriData.ApiUri}equipment?pageNo={pageNo}";

            if (!string.IsNullOrEmpty(categoryNormalizedName))
            {
                url += $"&category={Uri.EscapeDataString(categoryNormalizedName)}";
            }

            try
            {
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync();

                    return ResponseData<ListModel<Equipment>>.Error(
                        $"API вернул {(int)response.StatusCode} " +
                        $"{response.StatusCode}. Ответ: {errorBody}");
                }

                var data = await response.Content
                    .ReadFromJsonAsync<ResponseData<ListModel<Equipment>>>(_serializerOptions);

                return data ?? ResponseData<ListModel<Equipment>>
                    .Error("Пустой ответ от сервера");
            }
            catch (JsonException ex)
            {
                return ResponseData<ListModel<Equipment>>
                    .Error($"Ошибка: {ex.Message}");
            }
            catch (Exception ex)
            {
                return ResponseData<ListModel<Equipment>>
                    .Error($"Ошибка обращения к API: {ex.Message}");
            }
        }

        // ============================================================
        // GET: /api/equipment/{id}
        // ============================================================
        public async Task<ResponseData<Equipment>> GetProductByIdAsync(int id)
        {
            var url = $"{_uriData.ApiUri}equipment/{id}";

            try
            {
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    return ResponseData<Equipment>
                        .Error($"Данные не получены. Error: {response.StatusCode}");
                }

                var data = await response.Content
                    .ReadFromJsonAsync<Equipment>(_serializerOptions);

                return data != null
                    ? ResponseData<Equipment>.Success(data)
                    : ResponseData<Equipment>.Error("Пустой ответ");
            }
            catch (Exception ex)
            {
                return ResponseData<Equipment>.Error($"Ошибка: {ex.Message}");
            }
        }

        // ============================================================
        // POST: /api/equipment (с файлом)
        // ============================================================
        public async Task<ResponseData<Equipment>> CreateProductAsync(
            Equipment product, IFormFile? formFile)
        {
            var url = $"{_uriData.ApiUri}equipment";

            var content = new MultipartFormDataContent();

            // 1) JSON-объект
            var json = JsonSerializer.Serialize(product, _serializerOptions);
            content.Add(new StringContent(json, Encoding.UTF8, "application/json"), "equipmentJson");

            // 2) Файл
            if (formFile != null)
            {
                var stream = new StreamContent(formFile.OpenReadStream());
                content.Add(stream, "file", formFile.FileName);
            }

            var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = content };

            try
            {
                using var response = await SendAuthorizedAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    return ResponseData<Equipment>
                        .Error($"Объект не добавлен. Error: {response.StatusCode}");
                }

                var data = await response.Content
                    .ReadFromJsonAsync<Equipment>(_serializerOptions);

                return data != null
                    ? ResponseData<Equipment>.Success(data)
                    : ResponseData<Equipment>.Error("Пустой ответ");
            }
            catch (Exception ex)
            {
                return ResponseData<Equipment>.Error($"Ошибка: {ex.Message}");
            }
        }

        // ============================================================
        // PUT: /api/equipment/{id} (с файлом)
        // ============================================================
        public async Task UpdateProductAsync(int id, Equipment product, IFormFile? formFile)
        {
            var url = $"{_uriData.ApiUri}equipment/{id}";

            var content = new MultipartFormDataContent();
            var json = JsonSerializer.Serialize(product, _serializerOptions);
            content.Add(new StringContent(json, Encoding.UTF8, "application/json"), "equipmentJson");

            if (formFile != null)
            {
                var stream = new StreamContent(formFile.OpenReadStream());
                content.Add(stream, "file", formFile.FileName);
            }

            var request = new HttpRequestMessage(HttpMethod.Put, url) { Content = content };
            using var response = await SendAuthorizedAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new HttpRequestException(
                    $"Ошибка обновления оборудования: " +
                    $"{response.StatusCode}. {error}");
            }
        }

        // ============================================================
        // DELETE: /api/equipment/{id}
        // ============================================================
        public async Task DeleteProductAsync(int id)
        {
            var url = $"{_uriData.ApiUri}equipment/{id}";

            using var request =
                new HttpRequestMessage(HttpMethod.Delete, url);

            using var response =
                await SendAuthorizedAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new HttpRequestException(
                    $"Ошибка удаления оборудования: " +
                    $"{response.StatusCode}. {error}");
            }
        }
    }
}