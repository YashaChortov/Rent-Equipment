
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using RentEquipment.API.Data;
using RentEquipment.API.Use_Cases;
using RentEquipment.Domain.Entities;
using RentEquipment.Domain.Models;

namespace RentEquipment.API.EndPoints
{
    public static class EquipmentEndpoints
    {
        public static void MapEquipmentEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/equipment")
                              .WithTags(nameof(Equipment))
                              .DisableAntiforgery()
                              .RequireAuthorization("admin");

            // ============================================================
            // GET: /api/equipment
            // Получение списка оборудования с кэшированием
            // ============================================================
            group.MapGet("/", async (
                AppDbContext db,
                IConfiguration config,
                HybridCache cache,
                [FromQuery] string? category,
                [FromQuery] int pageNo = 1) =>
            {
                var cacheKey = $"equipment_{category ?? "all"}_{pageNo}";

                var result = await cache.GetOrCreateAsync(
                    cacheKey,
                    async cancellationToken =>
                    {
                        var query = db.Equipments
                            .Include(e => e.Category)
                            .AsQueryable();

                        if (!string.IsNullOrEmpty(category))
                        {
                            query = query.Where(
                                e => e.Category!.NormalizedName == category);
                        }

                        var pageSize = config.GetValue<int>(
                            "ItemsPerPage", 3);

                        var totalItems = await query.CountAsync();

                        var totalPages = (int)Math.Ceiling(
                            totalItems / (double)pageSize);

                        if (totalPages == 0)
                            totalPages = 1;

                        var currentPage = Math.Clamp(pageNo, 1, totalPages);

                        var items = await query
                            .OrderBy(e => e.Id)
                            .Skip((currentPage - 1) * pageSize)
                            .Take(pageSize)
                            .ToListAsync(cancellationToken);

                        var listModel = new ListModel<Equipment>
                        {
                            Items = items,
                            CurrentPage = currentPage,
                            TotalPages = totalPages
                        };

                        return ResponseData<ListModel<Equipment>>
                            .Success(listModel);
                    },
                    options: new HybridCacheEntryOptions
                    {
                        Expiration = TimeSpan.FromMinutes(1),
                        LocalCacheExpiration = TimeSpan.FromSeconds(30)
                    });

                return TypedResults.Ok(result);
            })
            .AllowAnonymous();

            // ============================================================
            // GET: /api/equipment/{id}
            // Получение оборудования по ID
            // ============================================================
            group.MapGet("/{id}", async Task<Results<Ok<Equipment>, NotFound>> (
                AppDbContext db,
                int id) =>
            {
                var equipment = await db.Equipments
                    .Include(e => e.Category)
                    .FirstOrDefaultAsync(e => e.Id == id);

                return equipment != null
                    ? TypedResults.Ok(equipment)
                    : TypedResults.NotFound();
            })
            .WithName("GetEquipmentById")
            .AllowAnonymous();

            // ============================================================
            // POST: /api/equipment
            // Добавление оборудования с изображением
            // ============================================================
            group.MapPost("/", async Task<IResult> (
                AppDbContext db,
                SaveImage saveImage,
                [FromForm] string equipmentJson,
                IFormFile? file) =>
            {
                var equipment =
                    System.Text.Json.JsonSerializer.Deserialize<Equipment>(
                        equipmentJson,
                        new System.Text.Json.JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                if (equipment == null)
                {
                    return TypedResults.BadRequest(
                        "Ошибка десериализации оборудования");
                }

                if (file != null && file.Length > 0)
                {
                    equipment.Image = await saveImage.HandleAsync(file);
                    equipment.MimeType = file.ContentType;
                }

                db.Equipments.Add(equipment);
                await db.SaveChangesAsync();

                return TypedResults.Created(
                    $"/api/equipment/{equipment.Id}",
                    equipment);
            });

            // ============================================================
            // PUT: /api/equipment/{id}
            // Изменение оборудования с возможностью замены изображения
            // ============================================================
            group.MapPut("/{id}", async Task<IResult> (
                AppDbContext db,
                SaveImage saveImage,
                int id,
                [FromForm] string equipmentJson,
                IFormFile? file) =>
            {
                var input =
                    System.Text.Json.JsonSerializer.Deserialize<Equipment>(
                        equipmentJson,
                        new System.Text.Json.JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                if (input == null || input.Id != id)
                {
                    return TypedResults.BadRequest(
                        "Некорректные данные оборудования");
                }

                var existing = await db.Equipments.FindAsync(id);

                if (existing == null)
                    return TypedResults.NotFound();

                existing.Name = input.Name;
                existing.Description = input.Description;
                existing.Price = input.Price;
                existing.CategoryId = input.CategoryId;

                if (file != null && file.Length > 0)
                {
                    // Удаление старого изображения
                    if (!string.IsNullOrEmpty(existing.Image) &&
                        existing.Image.Contains("/Images/"))
                    {
                        var oldFile = existing.Image.Substring(
                            existing.Image.IndexOf("/Images/") + 8);

                        var oldFullPath = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot",
                            "Images",
                            oldFile);

                        if (File.Exists(oldFullPath))
                            File.Delete(oldFullPath);
                    }

                    // Сохранение нового изображения
                    existing.Image = await saveImage.HandleAsync(file);
                    existing.MimeType = file.ContentType;
                }

                await db.SaveChangesAsync();

                return TypedResults.Ok(existing);
            });

            // ============================================================
            // DELETE: /api/equipment/{id}
            // Удаление оборудования
            // ============================================================
            group.MapDelete("/{id}", async Task<IResult> (
                AppDbContext db,
                int id) =>
            {
                var equipment = await db.Equipments.FindAsync(id);

                if (equipment == null)
                    return TypedResults.NotFound();

                // Удаление изображения
                if (!string.IsNullOrEmpty(equipment.Image) &&
                    equipment.Image.Contains("/Images/"))
                {
                    var fileName = equipment.Image.Substring(
                        equipment.Image.IndexOf("/Images/") + 8);

                    var fullPath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        "Images",
                        fileName);

                    if (File.Exists(fullPath))
                        File.Delete(fullPath);
                }

                db.Equipments.Remove(equipment);
                await db.SaveChangesAsync();

                return TypedResults.Ok();
            });
        }
    }
}
