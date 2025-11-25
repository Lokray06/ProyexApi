using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyexApi.Models;
using Npgsql;
using System.Diagnostics.CodeAnalysis;

namespace ProyexApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TagsController : ControllerBase
{
    private readonly ProyexDbContext _context;

    public TagsController(ProyexDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Tag>>> GetTags() => await _context.Tags.ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Tag>> GetTag(int id)
    {
        var tag = await _context.Tags.FindAsync(id);
        return tag == null ? NotFound() : tag;
    }

    [HttpPost]
    // CHANGED: From Task<ActionResult<Tag>> to Task<IActionResult>
    public async Task<IActionResult> PostTag(Tag tag)
    {
        _context.Tags.Add(tag);
        
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (HandleDbUpdateException(ex, out IActionResult? result)) return result!;
            throw;
        }

        return CreatedAtAction(nameof(GetTag), new { id = tag.Id }, tag);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTag(int id)
    {
        var tag = await _context.Tags.FindAsync(id);
        if (tag == null) return NotFound();
        
        _context.Tags.Remove(tag);
        
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (HandleDbUpdateException(ex, out IActionResult? result)) return result!;
            throw;
        }

        return NoContent();
    }

    private bool HandleDbUpdateException(DbUpdateException ex, [NotNullWhen(true)] out IActionResult? result)
    {
        result = null;
        if (ex.InnerException is PostgresException pgEx)
        {
            // Unique Violation (23505)
            if (pgEx.SqlState == "23505" && pgEx.ConstraintName == "tags_name_key")
            {
                result = Conflict(new { error = "A tag with this name already exists." });
                return true;
            }
            // FK Violation (23503)
            if (pgEx.SqlState == "23503" && pgEx.ConstraintName == "task_tags_tag_id_fkey")
            {
                result = Conflict(new { error = "Cannot delete Tag because it is assigned to Tasks." });
                return true;
            }
        }
        return false;
    }
}