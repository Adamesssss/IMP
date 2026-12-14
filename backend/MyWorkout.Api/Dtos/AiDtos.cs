using System.ComponentModel.DataAnnotations;

namespace MyWorkout.Api.Dtos;

// Co posílá frontend, když uživatel napíše AI trenérovi.
public class ChatRequest
{
    [Required(ErrorMessage = "Napiš zprávu.")]
    [MaxLength(1000, ErrorMessage = "Zpráva může mít nejvýš 1000 znaků.")]
    public string Message { get; set; } = "";
}

// Jedna zpráva v konverzaci.
public class ChatMessageDto
{
    public int Id { get; set; }
    public string Role { get; set; } = "";
    public string Content { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

// Co o uživateli AI trenér ví (zobrazuje se na stránce AI trenér).
public class AiContextDto
{
    public string? Goal { get; set; }
    public string? Level { get; set; }
    public decimal? WeightKg { get; set; }
    public int RecentWorkoutCount { get; set; }
}

// Odpověď na GET /api/ai/chat: historie konverzace a stav limitu.
public class ChatHistoryDto
{
    public bool Configured { get; set; }
    public int Limit { get; set; }
    public int Remaining { get; set; }
    public AiContextDto Context { get; set; } = new();
    public List<ChatMessageDto> Messages { get; set; } = new();
}

// Odpověď na POST /api/ai/chat: obě nové zprávy a kolik jich ještě zbývá.
public class ChatReplyDto
{
    public ChatMessageDto UserMessage { get; set; } = new();
    public ChatMessageDto Reply { get; set; } = new();
    public int Limit { get; set; }
    public int Remaining { get; set; }
}