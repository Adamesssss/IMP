using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyWorkout.Api.Data;
using MyWorkout.Api.Dtos;
using MyWorkout.Api.Models;
using MyWorkout.Api.Services;

namespace MyWorkout.Api.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProfileController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/profile – profil
    [HttpGet]
    public async Task<ActionResult<ProfileDto>> Get()
    {
        var user = await _db.Users.FindAsync(User.GetUserId());
        if (user == null)
            return Unauthorized();

        return ToDto(user);
    }

    // PUT /api/profile – uložení profilu (jméno, výška, hmotnost, úroveň, cíl)
    [HttpPut]
    public async Task<ActionResult<ProfileDto>> Update(UpdateProfileRequest request)
    {
        var user = await _db.Users.FindAsync(User.GetUserId());
        if (user == null)
            return Unauthorized();

        user.DisplayName = request.DisplayName.Trim();
        user.HeightCm = request.HeightCm;
        user.WeightKg = request.WeightKg;
        user.Level = request.Level;
        user.Goal = request.Goal;
        await _db.SaveChangesAsync();

        return ToDto(user);
    }

    private static ProfileDto ToDto(User user) => new()
    {
        Email = user.Email,
        DisplayName = user.DisplayName,
        HeightCm = user.HeightCm,
        WeightKg = user.WeightKg,
        Level = user.Level,
        Goal = user.Goal,
    };
}