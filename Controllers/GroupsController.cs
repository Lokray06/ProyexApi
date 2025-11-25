using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyexApi.Models;
using ProyexApi.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Npgsql;
using System.Diagnostics.CodeAnalysis;

namespace ProyexApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GroupsController : ControllerBase
{
    private readonly ProyexDbContext _context;
    private readonly IMapper _mapper;

    public GroupsController(ProyexDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    // GET: api/Groups
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GroupResponseDto>>> GetGroups()
    {
        var groupDtos = await _context.Groups
            .ProjectTo<GroupResponseDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
        return Ok(groupDtos);
    }

    // GET: api/Groups/5
    [HttpGet("{id}")]
    public async Task<ActionResult<GroupResponseDto>> GetGroup(int id)
    {
        var groupDto = await _context.Groups
            .Where(g => g.Id == id)
            .ProjectTo<GroupResponseDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        if (groupDto == null) return NotFound();

        return groupDto;
    }

    // PUT: api/Groups/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutGroup(int id, GroupUpdateDto groupDto)
    {
        var group = await _context.Groups.FindAsync(id);
        if (group == null) return NotFound();

        _mapper.Map(groupDto, group);
        _context.Entry(group).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Groups.Any(e => e.Id == id)) return NotFound();
            else throw;
        }
        catch (DbUpdateException ex)
        {
            if (HandleDbUpdateException(ex, out IActionResult? result)) return result!;
            throw;
        }

        return NoContent();
    }

    [HttpPost]
    // CHANGED: From Task<ActionResult<GroupResponseDto>> to Task<IActionResult>
    public async Task<IActionResult> PostGroup(GroupCreateDto groupDto)
    {
        var group = _mapper.Map<Group>(groupDto);
        group.CreatedAt = DateTime.UtcNow;

        _context.Groups.Add(group);
        
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (HandleDbUpdateException(ex, out IActionResult? result)) return result!;
            throw;
        }

        var responseDto = _mapper.Map<GroupResponseDto>(group);
        return CreatedAtAction(nameof(GetGroup), new { id = group.Id }, responseDto);
    }

    // DELETE: api/Groups/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGroup(int id)
    {
        var group = await _context.Groups.FindAsync(id);
        if (group == null) return NotFound();

        _context.Groups.Remove(group);
        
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
        if (ex.InnerException is PostgresException pgEx && pgEx.SqlState == "23503")
        {
            if (pgEx.ConstraintName == "groups_owner_id_fkey")
                result = BadRequest(new { error = "The specified Owner ID does not exist." });
            else if (pgEx.ConstraintName == "projects_owning_group_id_fkey")
                result = Conflict(new { error = "Cannot delete Group because it owns Projects." });
            else if (pgEx.ConstraintName == "user_groups_group_id_fkey")
                result = Conflict(new { error = "Cannot delete Group because it has Members." });
            else
                result = Conflict(new { error = "Database constraint violation.", detail = pgEx.Detail });

            return true;
        }
        return false;
    }
}