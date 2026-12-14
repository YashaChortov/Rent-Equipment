using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using RentEquipment.API.Data;
using RentEquipment.Domain.Entities;
using RentEquipment.Domain.Models;

namespace RentEquipment.API.EndPoints
{
    public static class CategoryEndpoints
    {
        public static void MapCategoryEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/category")
                              .WithTags(nameof(Category));

            // ============================================================
            // GET: /api/category (все категории)
            // ============================================================
            group.MapGet("/", async Task<IResult> (AppDbContext db) =>
            {
                var categories = await db.Categories.ToListAsync();
                return TypedResults.Ok(ResponseData<List<Category>>.Success(categories));
            });

            // ============================================================
            // GET: /api/category/{id}
            // ============================================================
            group.MapGet("/{id}", async Task<IResult> (AppDbContext db, int id) =>
            {
                var category = await db.Categories.FindAsync(id);
                if (category is null)
                    return TypedResults.NotFound(ResponseData<Category>.Error("Категория не найдена"));

                return TypedResults.Ok(ResponseData<Category>.Success(category));
            });

            // ============================================================
            // POST: /api/category
            // ============================================================
            group.MapPost("/", async Task<IResult> (AppDbContext db, Category category) =>
            {
                db.Categories.Add(category);
                await db.SaveChangesAsync();

                return TypedResults.Created($"/api/category/{category.Id}",
                    ResponseData<Category>.Success(category));
            });

            // ============================================================
            // PUT: /api/category/{id}
            // ============================================================
            group.MapPut("/{id}", async Task<IResult> (AppDbContext db, int id, Category input) =>
            {
                if (id != input.Id)
                    return TypedResults.BadRequest();

                var existing = await db.Categories.FindAsync(id);
                if (existing == null)
                    return TypedResults.NotFound();

                existing.Name = input.Name;
                existing.NormalizedName = input.NormalizedName;

                await db.SaveChangesAsync();

                return TypedResults.Ok(ResponseData<Category>.Success(existing));
            });

            // ============================================================
            // DELETE: /api/category/{id}
            // ============================================================
            group.MapDelete("/{id}", async Task<IResult> (AppDbContext db, int id) =>
            {
                var category = await db.Categories
                    .Include(c => c.Equipments)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (category == null)
                    return TypedResults.NotFound();

                // Проверка: есть ли оборудование в этой категории
                if (category.Equipments != null && category.Equipments.Any())
                {
                    return TypedResults.BadRequest(
                        ResponseData<Category>.Error("Нельзя удалить категорию, в которой есть оборудование."));
                }

                db.Categories.Remove(category);
                await db.SaveChangesAsync();

                return TypedResults.Ok(ResponseData<Category>.Success(category));
            });
        }
    }
}