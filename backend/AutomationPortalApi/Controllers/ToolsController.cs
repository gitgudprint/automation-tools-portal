using Microsoft.IdentityModel.JsonWebTokens;
using AutomationPortalApi.Data;
using AutomationPortalApi.Dtos;
using AutomationPortalApi.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutomationPortalApi.Controllers;

[ApiController]
[Authorize]
[Route("api/tools")]
public class ToolsController(AppDbContext db, ILogger<ToolsController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ToolResponse>>> GetAll()
    {
        var query = db.Tools.AsNoTracking();

        if (!User.IsInRole(Roles.Admin))
        {
            var userId = CurrentUserId();
            query = query.Where(t => t.IsActive && t.Accesses.Any(a => a.UserId == userId));
        }

        var tools = await query
            .OrderBy(t => t.Category).ThenBy(t => t.SortOrder).ThenBy(t => t.Name)
            .ToListAsync();
        return tools.Select(ToResponse).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ToolResponse>> GetById(int id)
    {
        var tool = await db.Tools.FindAsync(id);
        if (tool is null) return ToolNotFound(id);

        if (!User.IsInRole(Roles.Admin))
        {
            var userId = CurrentUserId();
            var hasAccess = await db.ToolAccesses.AnyAsync(a => a.ToolId == id && a.UserId == userId);
            if (!hasAccess) return Forbidden("Kamu belum diberi akses ke tool ini. Minta admin untuk menambahkan akses.");
            if (!tool.IsActive) return Forbidden("Tool ini sedang dinonaktifkan admin.");
        }

        return ToResponse(tool);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost]
    public async Task<ActionResult<ToolResponse>> Create(ToolRequest request)
    {
        var tool = new AutomationTool();
        Apply(tool, request);
        db.Tools.Add(tool);
        await db.SaveChangesAsync();

        logger.LogInformation("Tool {ToolId} dibuat oleh {Username}.", tool.Id, User.Identity?.Name);
        return CreatedAtAction(nameof(GetById), new { id = tool.Id }, ToResponse(tool));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ToolResponse>> Update(int id, ToolRequest request)
    {
        var tool = await db.Tools.FindAsync(id);
        if (tool is null) return ToolNotFound(id);

        Apply(tool, request);
        await db.SaveChangesAsync();

        logger.LogInformation("Tool {ToolId} diubah oleh {Username}.", tool.Id, User.Identity?.Name);
        return ToResponse(tool);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var tool = await db.Tools.FindAsync(id);
        if (tool is null) return ToolNotFound(id);

        db.Tools.Remove(tool);
        await db.SaveChangesAsync();

        logger.LogInformation("Tool {ToolId} dihapus oleh {Username}.", id, User.Identity?.Name);
        return NoContent();
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpGet("{id:int}/access")]
    public async Task<ActionResult<List<ToolAccessResponse>>> GetAccess(int id)
    {
        if (!await db.Tools.AnyAsync(t => t.Id == id)) return ToolNotFound(id);

        return await db.ToolAccesses
            .Where(a => a.ToolId == id)
            .OrderBy(a => a.User!.Username)
            .Select(a => new ToolAccessResponse { UserId = a.UserId, Username = a.User!.Username, GrantedAt = a.GrantedAt })
            .ToListAsync();
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost("{id:int}/access")]
    public async Task<ActionResult<ToolAccessResponse>> GrantAccess(int id, ToolAccessRequest request)
    {
        if (!await db.Tools.AnyAsync(t => t.Id == id)) return ToolNotFound(id);

        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
        if (user is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "User tidak ditemukan",
                detail: $"Username '{request.Username}' belum terdaftar.");
        }

        if (await db.ToolAccesses.AnyAsync(a => a.ToolId == id && a.UserId == user.Id))
        {
            return AccessAlreadyExists(user.Username);
        }

        var access = new ToolAccess { ToolId = id, UserId = user.Id };
        db.ToolAccesses.Add(access);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return AccessAlreadyExists(user.Username);
        }

        logger.LogInformation("Akses tool {ToolId} diberikan ke {Target} oleh {Username}.", id, user.Username, User.Identity?.Name);
        return StatusCode(StatusCodes.Status201Created,
            new ToolAccessResponse { UserId = user.Id, Username = user.Username, GrantedAt = access.GrantedAt });
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id:int}/access/{userId:int}")]
    public async Task<IActionResult> RevokeAccess(int id, int userId)
    {
        var access = await db.ToolAccesses.FirstOrDefaultAsync(a => a.ToolId == id && a.UserId == userId);
        if (access is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Akses tidak ditemukan",
                detail: $"User dengan id {userId} tidak punya akses ke tool {id}.");
        }

        db.ToolAccesses.Remove(access);
        await db.SaveChangesAsync();

        logger.LogInformation("Akses tool {ToolId} untuk user {UserId} dicabut oleh {Username}.", id, userId, User.Identity?.Name);
        return NoContent();
    }

    private int CurrentUserId() => int.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);

    private static void Apply(AutomationTool tool, ToolRequest request)
    {
        tool.Name = request.Name;
        tool.Description = request.Description;
        tool.Category = request.Category;
        tool.Url = request.Url;
        tool.SortOrder = request.SortOrder;
        tool.IsActive = request.IsActive;
    }

    private static ToolResponse ToResponse(AutomationTool tool) => new()
    {
        Id = tool.Id,
        Name = tool.Name,
        Description = tool.Description,
        Category = tool.Category,
        Url = tool.Url,
        SortOrder = tool.SortOrder,
        IsActive = tool.IsActive
    };

    private ObjectResult Forbidden(string detail) => Problem(
        statusCode: StatusCodes.Status403Forbidden,
        title: "Akses ditolak",
        detail: detail);

    private ObjectResult AccessAlreadyExists(string username) => Problem(
        statusCode: StatusCodes.Status409Conflict,
        title: "Akses sudah ada",
        detail: $"User '{username}' sudah punya akses ke tool ini.");

    private ObjectResult ToolNotFound(int id) => Problem(
        statusCode: StatusCodes.Status404NotFound,
        title: "Tool tidak ditemukan",
        detail: $"Tool dengan id {id} tidak ada.");
}
