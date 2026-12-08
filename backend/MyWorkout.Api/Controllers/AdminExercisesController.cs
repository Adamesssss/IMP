using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWorkout.Api.Data;
using MyWorkout.Api.Dtos;
using MyWorkout.Api.Models;

namespace MyWorkout.Api.Controllers;

// Správa databáze cviků kterou smí používat jen uživatel s rolí admin.
// Běžný přihlášený uživatel dostane 403 Forbidden, nepřihlášený 401 Unauthorized.
[ApiController]
[Route("api/admin/exercises")]
[Authorize(Roles = "admin")]
public class AdminExercisesController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminExercisesController(AppDbContext db)
    {
        _db = db;
    }

    // POST /api/admin/exercises – přidání cviku
    [HttpPost]
    public async Task<ActionResult<ExerciseDto>> Create(ExerciseRequest request)
    {
        var name = request.Name.Trim();
        if (await _db.Exercises.AnyAsync(e => e.Name == name))
            return Conflict(new { message = "Cvik s tímto názvem už existuje." });

        var exercise = new Exercise();
        CopyFromRequest(exercise, request);
        _db.Exercises.Add(exercise);
        await _db.SaveChangesAsync();

        return StatusCode(StatusCodes.Status201Created, ExercisesController.ToDto(exercise));
    }

    // PUT /api/admin/exercises/5 – úprava cviku
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ExerciseDto>> Update(int id, ExerciseRequest request)
    {
        var exercise = await _db.Exercises.FindAsync(id);
        if (exercise == null)
            return NotFound();

        var name = request.Name.Trim();
        if (await _db.Exercises.AnyAsync(e => e.Name == name && e.Id != id))
            return Conflict(new { message = "Cvik s tímto názvem už existuje." });

        CopyFromRequest(exercise, request);
        await _db.SaveChangesAsync();

        return ExercisesController.ToDto(exercise);
    }

    // DELETE /api/admin/exercises/5 – smazání cviku
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var exercise = await _db.Exercises.FindAsync(id);
        if (exercise == null)
            return NotFound();

        // Cvik použitý v nějakém tréninku smazat nejde (v databázi je na to omezení Restrict).
        if (await _db.WorkoutExercises.AnyAsync(we => we.ExerciseId == id))
            return Conflict(new { message = "Cvik je použitý v tréninku, nejde ho smazat." });

        _db.Exercises.Remove(exercise);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static void CopyFromRequest(Exercise exercise, ExerciseRequest request)
    {
        exercise.Name = request.Name.Trim();
        exercise.MuscleGroup = request.MuscleGroup.Trim();
        exercise.Equipment = Clean(request.Equipment);
        exercise.Difficulty = Clean(request.Difficulty);
        exercise.Description = Clean(request.Description);
        exercise.Rating = request.Rating;
        exercise.Source = Clean(request.Source);
    }

    // Prázdný text uloží jako NULL
    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}