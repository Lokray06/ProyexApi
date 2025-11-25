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
public class ProjectsController : ControllerBase
{
    private readonly ProyexDbContext _context;
    private readonly IMapper _mapper;

    public ProjectsController(ProyexDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    // GET: api/Projects
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjectResponseDto>>> GetProjects()
    {
        var projectDtos = await _context.Projects
            .ProjectTo<ProjectResponseDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
        return Ok(projectDtos);
    }

    // GET: api/Projects/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ProjectResponseDto>> GetProject(int id)
    {
        var projectDto = await _context.Projects
            .Where(p => p.Id == id)
            .ProjectTo<ProjectResponseDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        if (projectDto == null) return NotFound();

        return projectDto;
    }

    // PUT: api/Projects/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutProject(int id, ProjectUpdateDto projectDto)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project == null) return NotFound();

        _mapper.Map(projectDto, project);
        _context.Entry(project).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Projects.Any(e => e.Id == id)) return NotFound();
            else throw;
        }
        catch (DbUpdateException ex)
        {
            if (HandleDbUpdateException(ex, out IActionResult? result)) return result!;
            throw;
        }

        return NoContent();
    }

    // POST: api/Projects
    [HttpPost]
    // CHANGED: From Task<ActionResult<ProjectResponseDto>> to Task<IActionResult>
    public async Task<IActionResult> PostProject(ProjectCreateDto projectDto)
    {
        var project = _mapper.Map<Project>(projectDto);
        project.CreatedAt = DateTime.UtcNow;

        _context.Projects.Add(project);
        
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (HandleDbUpdateException(ex, out IActionResult? result)) return result!;
            throw;
        }

        var responseDto = _mapper.Map<ProjectResponseDto>(project);
        return CreatedAtAction(nameof(GetProject), new { id = project.Id }, responseDto);
    }

    // DELETE: api/Projects/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(int id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project == null) return NotFound();

        _context.Projects.Remove(project);
        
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
            if (pgEx.SqlState == "23503") // FK Violation
            {
                // POST violations (Owner/Group not found)
                if (pgEx.ConstraintName == "projects_owner_id_fkey")
                    result = BadRequest(new { error = "The specified Owner ID does not exist." });
                else if (pgEx.ConstraintName == "projects_owning_group_id_fkey")
                    result = BadRequest(new { error = "The specified Group ID does not exist." });
                
                // DELETE violations (Tasks exist)
                else if (pgEx.ConstraintName == "tasks_project_id_fkey")
                    result = Conflict(new { error = "Cannot delete Project because it contains Tasks." });
                else
                    result = Conflict(new { error = "Database constraint violation.", detail = pgEx.Detail });

                return true;
            }
        }
        return false;
    }
}