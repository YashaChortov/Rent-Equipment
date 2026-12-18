using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
                              .DisableAntiforgery() // Обязательно для приема Multipart/FormData
                              .RequireAuthorization("admin");

            // ============================================================
            // GET: /api/equipment
            // ============================================================
            group.MapGet("/", async (
                AppDbContext db,
                IConfiguration config,
                [FromQuery] string? category,
                [FromQuery] int pageNo = 1) =>
            {
                var query = db.Equipments
                              .Include(e => e.Category)
                              .AsQueryable();

                if (!string.IsNullOrEmpty(category))
                {
                    query = query.Where(e => e.Category!.NormalizedName == category);
                }

                var pageSize = config.GetValue<int>("ItemsPerPage", 3);

                var totalItems = await query.CountAsync();
                var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
                if (totalPages == 0) totalPages = 1;

                if (pageNo < 1) pageNo = 1;
                if (pageNo > totalPages) pageNo = totalPages;

                var items = await query
                    .OrderBy(e => e.Id)
                    .Skip((pageNo - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var listModel = new ListModel<Equipment>
                {
                    Items = items,
                    CurrentPage = pageNo,
                    TotalPages = totalPages
                };

                return TypedResults.Ok(
                    ResponseData<ListModel<Equipment>>.Success(listModel));
            })
            .AllowAnonymous();

        // ============================================================
        // GET: /api/equipment/{id}
        // ============================================================
        group.MapGet("/{id}", async Task<Results<Ok<Equipment>, NotFound>> (
                AppDbContext db,
                int id) =>
            {
                var equipment = await db.Equipments
                    .Include(e => e.Category)
                    .FirstOrDefaultAsync(e => e.Id == id);

                return equipment is not null
                    ? TypedResults.Ok(equipment)
                    : TypedResults.NotFound();
            })
            .WithName("GetEquipmentById")
            .AllowAnonymous();

            // ============================================================
            // POST: /api/equipment
            // ============================================================
            group.MapPost("/", async Task<IResult> (
                AppDbContext db,
                SaveImage saveImage,
                [FromForm] string equipmentJson,
                [FromForm] IFormFile? file) =>
            {
                var equipment = System.Text.Json.JsonSerializer.Deserialize<Equipment>(
                    equipmentJson,
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (equipment == null) return TypedResults.BadRequest("Ошибка десериализации");

                if (file != null)
                {
                    equipment.Image = await saveImage.HandleAsync(file);
                    equipment.MimeType = file.ContentType;
                }

                db.Equipments.Add(equipment);
                await db.SaveChangesAsync();

                return TypedResults.Created($"/api/equipment/{equipment.Id}", equipment);
            });

            // ============================================================
            // PUT: /api/equipment/{id}
            // ============================================================
            group.MapPut("/{id}", async Task<IResult> (
                AppDbContext db,
                SaveImage saveImage,
                int id,
                [FromForm] string equipmentJson,
                [FromForm] IFormFile? file) =>
            {
                var input = System.Text.Json.JsonSerializer.Deserialize<Equipment>(
                    equipmentJson,
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (input == null || input.Id != id) return TypedResults.BadRequest();

                var existing = await db.Equipments.FindAsync(id);
                if (existing == null) return TypedResults.NotFound();

                existing.Name = input.Name;
                existing.Description = input.Description;
                existing.Price = input.Price;
                existing.CategoryId = input.CategoryId;

                if (file != null)
                {
                    // Удалить старое изображение
                    if (!string.IsNullOrEmpty(existing.Image) && existing.Image.Contains("/Images/"))
                    {
                        var oldFile = existing.Image.Substring(existing.Image.IndexOf("/Images/") + 8);
                        var oldFull = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", oldFile);
                        if (File.Exists(oldFull)) File.Delete(oldFull);
                    }

                    // Сохранить новое
                    existing.Image = await saveImage.HandleAsync(file);
                    existing.MimeType = file.ContentType;
                }

                await db.SaveChangesAsync();
                return TypedResults.Ok(existing);
            });

            // ============================================================
            // DELETE: /api/equipment/{id}
            // ============================================================
            group.MapDelete("/{id}", async Task<IResult> (AppDbContext db, int id) =>
            {
                var equipment = await db.Equipments.FindAsync(id);
                if (equipment == null) return TypedResults.NotFound();

                if (!string.IsNullOrEmpty(equipment.Image) && equipment.Image.Contains("/Images/"))
                {
                    var fileName = equipment.Image.Substring(equipment.Image.IndexOf("/Images/") + 8);
                    var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", fileName);
                    if (File.Exists(fullPath)) File.Delete(fullPath);
                }

                db.Equipments.Remove(equipment);
                await db.SaveChangesAsync();
                return TypedResults.Ok();
            });
        }
    }
}