using System.ComponentModel.DataAnnotations;

namespace MyWorkout.Api.Dtos;

// Co backend vrací o profilu přihlášeného uživatele.
public class ProfileDto
{
    public string Email { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public int? HeightCm { get; set; }
    public decimal? WeightKg { get; set; }
    public string? Level { get; set; }
    public string? Goal { get; set; }
}

// Co posílá frontend při uložení profilu. E-mail se tady měnit nedá.
public class UpdateProfileRequest
{
    [Required(ErrorMessage = "Zadej jméno.")]
    [MaxLength(50, ErrorMessage = "Jméno může mít nejvýš 50 znaků.")]
    public string DisplayName { get; set; } = "";

    [Range(100, 250, ErrorMessage = "Výška musí být 100 až 250 cm.")]
    public int? HeightCm { get; set; }

    [Range(30.0, 300.0, ErrorMessage = "Hmotnost musí být 30 až 300 kg.")]
    public decimal? WeightKg { get; set; }

    // null = uživatel úroveň nevyplnil.
    [AllowedValues(null, "Začátečník", "Mírně pokročilý", "Pokročilý",
        ErrorMessage = "Úroveň musí být Začátečník, Mírně pokročilý nebo Pokročilý.")]
    public string? Level { get; set; }

    [AllowedValues(null, "Nabrat svaly", "Zhubnout", "Síla",
        ErrorMessage = "Cíl musí být Nabrat svaly, Zhubnout nebo Síla.")]
    public string? Goal { get; set; }
}