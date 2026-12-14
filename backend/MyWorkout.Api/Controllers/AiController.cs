using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWorkout.Api.Data;
using MyWorkout.Api.Dtos;
using MyWorkout.Api.Models;
using MyWorkout.Api.Services;

namespace MyWorkout.Api.Controllers;

[ApiController]
[Route("api/ai")]
[Authorize]
public class AiController : ControllerBase
{
    // Kolik předchozích zpráv konverzace se pošle AI službě jako kontext.
    private const int HistoryForModel = 10;

    private readonly AppDbContext _db;
    private readonly AiTrainerClient _ai;
    private readonly AiPromptBuilder _prompts;
    private readonly int _limitPerHour;

    public AiController(AppDbContext db, AiTrainerClient ai, AiPromptBuilder prompts, IConfiguration config)
    {
        _db = db;
        _ai = ai;
        _prompts = prompts;
        _limitPerHour = config.GetValue("Ai:MessagesPerHour", 20);
    }

    // GET /api/ai/chat – historie konverzace, kolik zpráv zbývá a co AI ví
    [HttpGet("chat")]
    public async Task<ChatHistoryDto> GetChat()
    {
        var userId = User.GetUserId();

        // Posledních 50 zpráv, v pořadí od nejstarší po nejnovější.
        var messages = await _db.ChatMessages
            .Where(m => m.UserId == userId)
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id)
            .Take(50)
            .ToListAsync();
        messages.Reverse();

        return new ChatHistoryDto
        {
            Configured = _ai.IsConfigured,
            Limit = _limitPerHour,
            Remaining = _limitPerHour - await CountUsedInLastHourAsync(userId),
            Context = await _prompts.GetContextAsync(userId),
            Messages = messages.Select(ToDto).ToList(),
        };
    }

    // POST /api/ai/chat – pošle zprávu AI trenérovi a vrátí jeho odpověď
    [HttpPost("chat")]
    public async Task<ActionResult<ChatReplyDto>> Send(ChatRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();

        // 0) Bez API klíče AI trenér nefunguje (zbytek aplikace ano).
        if (!_ai.IsConfigured)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                message = "AI trenér není na serveru nastavený.",
            });
        }

        // 1) Limit zpráv za hodinu (kvůli nákladům na AI službu).
        var used = await CountUsedInLastHourAsync(userId);
        if (used >= _limitPerHour)
        {
            return StatusCode(StatusCodes.Status429TooManyRequests, new
            {
                message = $"Vyčerpal jsi limit {_limitPerHour} zpráv za hodinu. Zkus to prosím později.",
            });
        }

        // 2) System prompt s daty uživatele + posledních několik zpráv konverzace.
        var systemPrompt = await _prompts.BuildSystemPromptAsync(userId);
        var history = await _db.ChatMessages
            .Where(m => m.UserId == userId)
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id)
            .Take(HistoryForModel)
            .ToListAsync();
        history.Reverse();

        var messages = history.Select(m => new AiMessage(m.Role, m.Content)).ToList();
        // Konverzace pro AI musí začínat zprávou uživatele.
        while (messages.Count > 0 && messages[0].Role != "user")
            messages.RemoveAt(0);
        var text = request.Message.Trim();
        messages.Add(new AiMessage("user", text));

        // 3) Dotaz na AI službu.
        string answer;
        try
        {
            answer = await _ai.AskAsync(systemPrompt, messages, cancellationToken);
        }
        catch (AiServiceException)
        {
            // Nic se neuloží a zpráva se nezapočítá do limitu – uživatel to může zkusit znovu.
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                message = "AI trenér teď neodpovídá. Zkus to prosím za chvíli.",
            });
        }

        // 4) Uložení otázky i odpovědi do historie.
        var now = DateTime.UtcNow;
        var userMessage = new ChatMessage { UserId = userId, Role = "user", Content = text, CreatedAt = now };
        var reply = new ChatMessage { UserId = userId, Role = "assistant", Content = answer, CreatedAt = now.AddMilliseconds(1) };
        _db.ChatMessages.AddRange(userMessage, reply);
        await _db.SaveChangesAsync(CancellationToken.None);

        return new ChatReplyDto
        {
            UserMessage = ToDto(userMessage),
            Reply = ToDto(reply),
            Limit = _limitPerHour,
            Remaining = _limitPerHour - (used + 1),
        };
    }

    // Kolik zpráv poslal uživatel AI trenérovi za poslední hodinu.
    private Task<int> CountUsedInLastHourAsync(int userId)
    {
        var since = DateTime.UtcNow.AddHours(-1);
        return _db.ChatMessages.CountAsync(m => m.UserId == userId && m.Role == "user" && m.CreatedAt >= since);
    }

    private static ChatMessageDto ToDto(ChatMessage m) => new()
    {
        Id = m.Id,
        Role = m.Role,
        Content = m.Content,
        CreatedAt = m.CreatedAt,
    };
}