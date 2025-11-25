using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyexApi.Models;
using ProyexApi.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Npgsql;
using System.Diagnostics.CodeAnalysis;
using Task = ProyexApi.Models.Task;

namespace ProyexApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TasksController : ControllerBase
{
    private readonly ProyexDbContext _context;
    private readonly IMapper _mapper;

    public TasksController(ProyexDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    // GET: api/Tasks
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskResponseDto>>> GetTasks()
    {
        var taskDtos = await _context.Tasks
            .ProjectTo<TaskResponseDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
        return Ok(taskDtos);
    }

    // GET: api/Tasks/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TaskResponseDto>> GetTask(int id)
    {
        var taskDto = await _context.Tasks
            .Where(t => t.Id == id)
            .ProjectTo<TaskResponseDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        if (taskDto == null) return NotFound();

        return taskDto;
    }

    // PUT: api/Tasks/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTask(int id, TaskUpdateDto taskDto)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) return NotFound();

        _mapper.Map(taskDto, task);
        task.UpdatedAt = DateTime.UtcNow;

        _context.Entry(task).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Tasks.Any(e => e.Id == id)) return NotFound();
            else throw;
        }
        catch (DbUpdateException ex)
        {
            if (HandleDbUpdateException(ex, out IActionResult? result)) return result!;
            throw;
        }

        return NoContent();
    }

    // POST: api/Tasks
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
        return CreatedAtAction(nameof(GetTask), new { id = group.Id }, responseDto);
    }
    // DELETE: api/Tasks/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) return NotFound();

        _context.Tasks.Remove(task);
        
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
            // Invalid data on Create/Update
            if (pgEx.ConstraintName == "tasks_project_id_fkey")
                result = BadRequest(new { error = "The specified Project ID does not exist." });
            else if (pgEx.ConstraintName == "tasks_assigned_to_user_id_fkey")
                result = BadRequest(new { error = "The specified Assigned User ID does not exist." });
            // Deletion Blockers
            else if (pgEx.ConstraintName == "comments_task_id_fkey")
                result = Conflict(new { error = "Cannot delete Task because it has Comments." });
            else if (pgEx.ConstraintName == "task_tags_task_id_fkey")
                result = Conflict(new { error = "Cannot delete Task because it has Tags." });
            else
                result = Conflict(new { error = "Database constraint violation.", detail = pgEx.Detail });

            return true;
        }
        return false;
    }
}