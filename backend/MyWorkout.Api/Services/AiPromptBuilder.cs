using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MyWorkout.Api.Data;
using MyWorkout.Api.Dtos;

namespace MyWorkout.Api.Services;

// Sestaví systémový pokyn (system prompt) pro AI trenéra z dat přihlášeného uživatele.
// Posílají se jen data potřebná pro odpověď: cíl, úroveň, výška, hmotnost a poslední tréninky.

public class AiPromptBuilder
{
    // Kolik posledních tréninků AI dostane.
    public const int RecentWorkoutCount = 5;

    private static readonly CultureInfo Czech = CultureInfo.GetCultureInfo("cs-CZ");
    private readonly AppDbContext _db;

    public AiPromptBuilder(AppDbContext db)
    {
        _db = db;
    }

    // Co o uživateli AI ví – stejné údaje se zobrazují na stránce AI trenér.
    public async Task<AiContextDto> GetContextAsync(int userId)
    {
        var user = await _db.Users.SingleAsync(u => u.Id == userId);
        var workoutCount = await _db.Workouts.CountAsync(w => w.UserId == userId);

        return new AiContextDto
        {
            Goal = user.Goal,
            Level = user.Level,
            WeightKg = user.WeightKg,
            RecentWorkoutCount = Math.Min(workoutCount, RecentWorkoutCount),
        };
    }

    public async Task<string> BuildSystemPromptAsync(int userId)
    {
        var user = await _db.Users.SingleAsync(u => u.Id == userId);

        var workouts = await _db.Workouts
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.Date)
            .ThenByDescending(w => w.Id)
            .Take(RecentWorkoutCount)
            .Include(w => w.WorkoutExercises).ThenInclude(we => we.Exercise)
            .Include(w => w.WorkoutExercises).ThenInclude(we => we.Sets)
            .ToListAsync();

        var exercises = await _db.Exercises
            .OrderBy(e => e.MuscleGroup)
            .ThenBy(e => e.Name)
            .Select(e => new { e.Name, e.MuscleGroup, e.Equipment })
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Jsi AI trenér ve webové aplikaci MyWorkout pro evidenci silového tréninku.");
        sb.AppendLine("Odpovídej česky, věcně a stručně (nejvýš asi 150 slov). Uživateli tykej.");
        sb.AppendLine("Piš prostý text bez Markdownu. Odrážky začínej pomlčkou.");
        sb.AppendLine("Věnuj se pouze cvičení, výživě a regeneraci. Na dotaz mimo tato témata zdvořile odmítni odpovědět a nabídni pomoc s tréninkem.");
        sb.AppendLine("Cviky doporučuj pouze z databáze cviků níže a používej jejich přesné názvy.");
        sb.AppendLine("Nejsi lékař. Při bolesti, zranění nebo zdravotních potížích doporuč odborníka a cvičení nedoporučuj.");
        sb.AppendLine($"Dnešní datum: {DateTime.Now.ToString("d. M. yyyy", Czech)}.");
        sb.AppendLine();

        sb.AppendLine("ÚDAJE O UŽIVATELI");
        sb.AppendLine($"- Cíl: {user.Goal ?? "neuvedeno"}");
        sb.AppendLine($"- Úroveň: {user.Level ?? "neuvedeno"}");
        sb.AppendLine($"- Výška: {(user.HeightCm.HasValue ? $"{user.HeightCm} cm" : "neuvedeno")}");
        sb.AppendLine($"- Hmotnost: {(user.WeightKg.HasValue ? $"{user.WeightKg.Value.ToString("0.##", Czech)} kg" : "neuvedeno")}");
        sb.AppendLine();

        sb.AppendLine($"POSLEDNÍ TRÉNINKY (nejvýš {RecentWorkoutCount}, od nejnovějšího)");
        if (workouts.Count == 0)
            sb.AppendLine("- Uživatel zatím nemá žádný trénink.");
        foreach (var w in workouts)
        {
            var title = string.IsNullOrWhiteSpace(w.Name) ? "Trénink" : w.Name;
            sb.AppendLine($"- {w.Date.ToString("d. M. yyyy", Czech)}, {title}:");
            foreach (var we in w.WorkoutExercises.OrderBy(x => x.OrderIndex))
            {
                var sets = string.Join(", ", we.Sets.OrderBy(s => s.SetNumber)
                    .Select(s => $"{s.Reps}× {s.WeightKg.ToString("0.##", Czech)} kg"));
                sb.AppendLine($"  {we.Exercise!.Name} ({we.Exercise.MuscleGroup}): {sets}");
            }
        }
        sb.AppendLine();

        sb.AppendLine("DATABÁZE CVIKŮ (název – svalová skupina – vybavení)");
        foreach (var e in exercises)
            sb.AppendLine($"- {e.Name} – {e.MuscleGroup} – {e.Equipment ?? "bez vybavení"}");

        return sb.ToString();
    }
}