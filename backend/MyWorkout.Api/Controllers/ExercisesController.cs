using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWorkout.Api.Data;
using MyWorkout.Api.Dtos;
using MyWorkout.Api.Models;

namespace MyWorkout.Api.Controllers;

[ApiController]
[Route("api/exercises")]
[Authorize]
public class ExercisesController : ControllerBase
{
    private readonly AppDbContext _db;

    public ExercisesController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/exercises?muscleGroup=Nohy&equipment=Jednoručky&search=dřep
    // seznam cviků. Všechny tři filtry jsou nepovinné
    // nejdřív cviky s hodnocením (od nejlepšího), pak podle názvu.
    [HttpGet]
    public async Task<List<ExerciseDto>> GetAll(string? muscleGroup, string? equipment, string? search)
    {
        var query = _db.Exercises.AsQueryable();

        if (!string.IsNullOrWhiteSpace(muscleGroup))
            query = query.Where(e => e.MuscleGroup == muscleGroup);
        if (!string.IsNullOrWhiteSpace(equipment))
            query = query.Where(e => e.Equipment == equipment);
        if (!string.IsNullOrWhiteSpace(search))
        {
            // ILike = hledání bez ohledu na velká a malá písmena (funkce PostgreSQL).
            var pattern = $"%{search.Trim()}%";
            query = query.Where(e => EF.Functions.ILike(e.Name, pattern));
        }

        return await query
            .OrderByDescending(e => e.Rating.HasValue)
            .ThenByDescending(e => e.Rating)
            .ThenBy(e => e.Name)
            .Select(e => ToDto(e))
            .ToListAsync();
    }

    // Převod z databázové třídy na DTO. Používá ho i AdminExercisesController.
    public static ExerciseDto ToDto(Exercise e) => new()
    {
        Id = e.Id,
        Name = e.Name,
        MuscleGroup = e.MuscleGroup,
        Equipment = e.Equipment,
        Difficulty = e.Difficulty,
        Description = e.Description,
        Rating = e.Rating,
        Source = e.Source,
    };
}