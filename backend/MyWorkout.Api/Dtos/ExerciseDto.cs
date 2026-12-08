using System.ComponentModel.DataAnnotations;

namespace MyWorkout.Api.Dtos;

// Co backend vrací o jednom cviku.
public class ExerciseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string MuscleGroup { get; set; } = "";
    public string? Equipment { get; set; }
    public string? Difficulty { get; set; }
    public string? Description { get; set; }
    public int? Rating { get; set; }
    public string? Source { get; set; }
}

// Co posílá administrátor při přidání nebo úpravě cviku.
public class ExerciseRequest
{
    [Required(ErrorMessage = "Zadej název cviku.")]
    [MaxLength(100, ErrorMessage = "Název může mít nejvýš 100 znaků.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Vyber svalovou skupinu.")]
    [MaxLength(50, ErrorMessage = "Svalová skupina může mít nejvýš 50 znaků.")]
    public string MuscleGroup { get; set; } = "";

    [MaxLength(50, ErrorMessage = "Vybavení může mít nejvýš 50 znaků.")]
    public string? Equipment { get; set; }

    [AllowedValues(null, "Začátečník", "Mírně pokročilý", "Pokročilý",
        ErrorMessage = "Obtížnost musí být Začátečník, Mírně pokročilý nebo Pokročilý.")]
    public string? Difficulty { get; set; }

    [MaxLength(2000, ErrorMessage = "Popis může mít nejvýš 2000 znaků.")]
    public string? Description { get; set; }

    [Range(1, 10, ErrorMessage = "Hodnocení musí být 1 až 10.")]
    public int? Rating { get; set; }

    [MaxLength(200, ErrorMessage = "Zdroj může mít nejvýš 200 znaků.")]
    public string? Source { get; set; }
}