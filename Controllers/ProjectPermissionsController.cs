using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyexApi.Models;
using Npgsql;
using System.Diagnostics.CodeAnalysis;

namespace ProyexApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProjectPermissionsController : ControllerBase
{
    private readonly ProyexDbContext _context;

    public ProjectPermissionsController(ProyexDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjectPermission>>> GetProjectPermissions() => await _context.ProjectPermissions.ToListAsync();

    [HttpGet("{userId}/{projectId}")]
    public async Task<ActionResult<ProjectPermission>> GetProjectPermission(int userId, int projectId)
    {
        var pp = await _context.ProjectPermissions.FindAsync(userId, projectId);
        return pp == null ? NotFound() : pp;
    }

    [HttpPost]
    // CHANGED: From Task<ActionResult<ProjectPermission>> to Task<IActionResult>
    public async Task<IActionResult> PostProjectPermission(ProjectPermission pp)
    {
        _context.ProjectPermissions.Add(pp);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (HandleDbUpdateException(ex, out IActionResult? result)) return result!;
            throw;
        }

        return CreatedAtAction(nameof(GetProjectPermission), new { userId = pp.UserId, projectId = pp.ProjectId }, pp);
    }

    [HttpPut("{userId}/{projectId}")]
    public async Task<IActionResult> PutProjectPermission(int userId, int projectId, ProjectPermission pp)
    {
        if (userId != pp.UserId || projectId != pp.ProjectId) return BadRequest();
        _context.Entry(pp).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PermissionExists(userId, projectId)) return NotFound();
            else throw;
        }

        return NoContent();
    }

    [HttpDelete("{userId}/{projectId}")]
    public async Task<IActionResult> DeleteProjectPermission(int userId, int projectId)
    {
        var pp = await _context.ProjectPermissions.FindAsync(userId, projectId);
        if (pp == null) return NotFound();
        _context.ProjectPermissions.Remove(pp);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private bool PermissionExists(int userId, int projectId) => _context.ProjectPermissions.Any(e => e.UserId == userId && e.ProjectId == projectId);

    private bool HandleDbUpdateException(DbUpdateException ex, [NotNullWhen(true)] out IActionResult? result)
    {
        result = null;
        if (ex.InnerException is PostgresException pgEx)
        {
            if (pgEx.SqlState == "23505") // Unique/PK violation
            {
                result = Conflict(new { error = "Permission already exists for this User and Project." });
                return true;
            }
            if (pgEx.SqlState == "23503") // FK violation (User or Project doesn't exist)
            {
                result = BadRequest(new { error = "Invalid User ID or Project ID." });
                return true;
            }
        }
        return false;
    }
}