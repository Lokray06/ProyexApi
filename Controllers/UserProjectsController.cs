using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyexApi.Models;
using Npgsql;
using System.Diagnostics.CodeAnalysis;

namespace ProyexApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserProjectsController : ControllerBase
{
    private readonly ProyexDbContext _context;

    public UserProjectsController(ProyexDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserProject>>> GetUserProjects() => await _context.UserProjects.ToListAsync();

    [HttpGet("{userId}/{projectId}")]
    public async Task<ActionResult<UserProject>> GetUserProject(int userId, int projectId)
    {
        var userProject = await _context.UserProjects.FindAsync(userId, projectId);
        return userProject == null ? NotFound() : userProject;
    }

    [HttpPost]
    // CHANGED: From Task<ActionResult<UserProject>> to Task<IActionResult>
    public async Task<IActionResult> PostUserProject(UserProject userProject)
    {
        _context.UserProjects.Add(userProject);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (HandleDbUpdateException(ex, out IActionResult? result)) return result!;
            throw;
        }

        return CreatedAtAction(nameof(GetUserProject), new { userId = userProject.UserId, projectId = userProject.ProjectId }, userProject);
    }

    [HttpPut("{userId}/{projectId}")]
    public async Task<IActionResult> PutUserProject(int userId, int projectId, UserProject userProject)
    {
        if (userId != userProject.UserId || projectId != userProject.ProjectId) return BadRequest();
        _context.Entry(userProject).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!UserProjectExists(userId, projectId)) return NotFound();
            else throw;
        }
        return NoContent();
    }

    [HttpDelete("{userId}/{projectId}")]
    public async Task<IActionResult> DeleteUserProject(int userId, int projectId)
    {
        var userProject = await _context.UserProjects.FindAsync(userId, projectId);
        if (userProject == null) return NotFound();
        _context.UserProjects.Remove(userProject);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private bool UserProjectExists(int userId, int projectId) => _context.UserProjects.Any(e => e.UserId == userId && e.ProjectId == projectId);

    private bool HandleDbUpdateException(DbUpdateException ex, [NotNullWhen(true)] out IActionResult? result)
    {
        result = null;
        if (ex.InnerException is PostgresException pgEx)
        {
            if (pgEx.SqlState == "23505") // PK violation
            {
                result = Conflict(new { error = "User is already assigned to this project." });
                return true;
            }
            if (pgEx.SqlState == "23503") // FK violation
            {
                result = BadRequest(new { error = "Invalid User ID or Project ID." });
                return true;
            }
        }
        return false;
    }
}