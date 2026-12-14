namespace MyWorkout.Api.Models;

// Jedna zpráva v konverzaci s AI trenérem. Patří vždy jednomu uživateli (UserId).
public class ChatMessage
{
    public int Id { get; set; }
    public int UserId { get; set; }

    // "user" = zpráva od uživatele, "assistant" = odpověď AI trenéra.
    public string Role { get; set; } = "";
    public string Content { get; set; } = "";
    public DateTime CreatedAt { get; set; }

    public User? User { get; set; }
}