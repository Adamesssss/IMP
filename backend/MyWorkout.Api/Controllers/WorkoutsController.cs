using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWorkout.Api.Data;
using MyWorkout.Api.Dtos;
using MyWorkout.Api.Models;
using MyWorkout.Api.Services;

namespace MyWorkout.Api.Controllers;

[ApiController]
[Route("api/workouts")]
[Authorize]
public class WorkoutsController : ControllerBase
{
    private readonly AppDbContext _db;

    public WorkoutsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/workouts – tréninky od nejnovějšího
    [HttpGet]
    public async Task<List<WorkoutListItemDto>> GetMine()
    {
        var userId = User.GetUserId();

        return await _db.Workouts
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.Date)
            .ThenByDescending(w => w.Id)
            .Select(w => new WorkoutListItemDto
            {
                Id = w.Id,
                Date = w.Date,
                Name = w.Name,
                DurationMin = w.DurationMin,
                ExerciseCount = w.WorkoutExercises.Count,
                SetCount = w.WorkoutExercises.SelectMany(we => we.Sets).Count(),
                VolumeKg = w.WorkoutExercises.SelectMany(we => we.Sets).Sum(s => s.Reps * s.WeightKg),
            })
            .ToListAsync();
    }

    // GET /api/workouts/5 – jeden trénink se všemi cviky a sériemi
    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkoutDetailDto>> GetById(int id)
    {
        var userId = User.GetUserId();
        var workout = await LoadMineAsync(id, userId);

        if (workout == null)
            return NotFound();

        return ToDetail(workout);
    }

    // POST /api/workouts – uložení nového tréninku
    [HttpPost]
    public async Task<ActionResult<WorkoutDetailDto>> Create(CreateWorkoutRequest request)
    {
        var userId = User.GetUserId();

        if (!await AllExercisesExistAsync(request))
            return ValidationProblem(ModelState);

        var workout = new Workout { UserId = userId };
        CopyFromRequest(workout, request);

        _db.Workouts.Add(workout);
        await _db.SaveChangesAsync();

        // Načte trénink znovu i s názvy cviků a vrátí ho (201 Created).
        var saved = await LoadMineAsync(workout.Id, userId);
        return CreatedAtAction(nameof(GetById), new { id = workout.Id }, ToDetail(saved!));
    }

    // PUT /api/workouts/5 – úprava tréninku (datum, název, cviky i série)
    [HttpPut("{id:int}")]
    public async Task<ActionResult<WorkoutDetailDto>> Update(int id, CreateWorkoutRequest request)
    {
        var userId = User.GetUserId();

        // Stejná podmínka jako u detailu: cizí trénink vypadá, jako by neexistoval.
        var workout = await LoadMineAsync(id, userId);
        if (workout == null)
            return NotFound();

        if (!await AllExercisesExistAsync(request))
            return ValidationProblem(ModelState);

        
        // Vše se uloží jedním SaveChangesAsync, takže v databázi nezůstane polovičatý stav.
        _db.WorkoutExercises.RemoveRange(workout.WorkoutExercises);
        workout.WorkoutExercises.Clear();
        CopyFromRequest(workout, request);

        await _db.SaveChangesAsync();

        var saved = await LoadMineAsync(id, userId);
        return ToDetail(saved!);
    }

    // DELETE /api/workouts/5 – smazání tréninku
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.GetUserId();

        // Kontrola vlastníka je přímo v dotazu: najde se jen trénink přihlášeného uživatele.
        var workout = await _db.Workouts.SingleOrDefaultAsync(w => w.Id == id && w.UserId == userId);
        if (workout == null)
            return NotFound();

        // Cviky v tréninku a jejich série smaže databáze sama (kaskádové mazání).
        _db.Workouts.Remove(workout);
        await _db.SaveChangesAsync();

        // 204 No Content = povedlo se, nic dalšího nevracím.
        return NoContent();
    }

    // Pomocné metody

    // Načte trénink jen tehdy když patří přihlášenému uživateli (jinak vrátí null).
    private Task<Workout?> LoadMineAsync(int id, int userId)
    {
        return _db.Workouts
            .Include(w => w.WorkoutExercises).ThenInclude(we => we.Exercise)
            .Include(w => w.WorkoutExercises).ThenInclude(we => we.Sets)
            .SingleOrDefaultAsync(w => w.Id == id && w.UserId == userId);
    }

    // Všechny vybrané cviky musí existovat v databázi cviků. Když ne, zapíše chybu do ModelState.
    private async Task<bool> AllExercisesExistAsync(CreateWorkoutRequest request)
    {
        var exerciseIds = request.Exercises.Select(e => e.ExerciseId).Distinct().ToList();
        var foundCount = await _db.Exercises.CountAsync(e => exerciseIds.Contains(e.Id));
        if (foundCount == exerciseIds.Count)
            return true;

        ModelState.AddModelError(nameof(request.Exercises), "Některý z vybraných cviků neexistuje.");
        return false;
    }

    // Přenese údaje z požadavku do tréninku. Pořadí cviků a čísla sérií dopočítá server.
    private static void CopyFromRequest(Workout workout, CreateWorkoutRequest request)
    {
        workout.Date = request.Date!.Value;
        workout.Name = string.IsNullOrWhiteSpace(request.Name) ? null : request.Name.Trim();
        workout.Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();
        workout.DurationMin = request.DurationMin;

        for (var i = 0; i < request.Exercises.Count; i++)
        {
            var exerciseRequest = request.Exercises[i];
            var workoutExercise = new WorkoutExercise
            {
                ExerciseId = exerciseRequest.ExerciseId,
                OrderIndex = i + 1,
            };

            for (var j = 0; j < exerciseRequest.Sets.Count; j++)
            {
                workoutExercise.Sets.Add(new WorkoutSet
                {
                    SetNumber = j + 1,
                    Reps = exerciseRequest.Sets[j].Reps!.Value,
                    WeightKg = exerciseRequest.Sets[j].WeightKg!.Value,
                });
            }

            workout.WorkoutExercises.Add(workoutExercise);
        }
    }

    private static WorkoutDetailDto ToDetail(Workout w)
    {
        var exercises = w.WorkoutExercises
            .OrderBy(we => we.OrderIndex)
            .Select(we => new WorkoutExerciseDto
            {
                ExerciseId = we.ExerciseId,
                Name = we.Exercise!.Name,
                MuscleGroup = we.Exercise.MuscleGroup,
                Equipment = we.Exercise.Equipment,
                OrderIndex = we.OrderIndex,
                Sets = we.Sets
                    .OrderBy(s => s.SetNumber)
                    .Select(s => new SetDto { SetNumber = s.SetNumber, Reps = s.Reps, WeightKg = s.WeightKg })
                    .ToList(),
            })
            .ToList();

        return new WorkoutDetailDto
        {
            Id = w.Id,
            Date = w.Date,
            Name = w.Name,
            Note = w.Note,
            DurationMin = w.DurationMin,
            VolumeKg = exercises.SelectMany(e => e.Sets).Sum(s => s.Reps * s.WeightKg),
            Exercises = exercises,
        };
    }
}