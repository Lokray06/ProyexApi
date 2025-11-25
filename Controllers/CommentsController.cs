using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyexApi.Models;
using ProyexApi.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Npgsql; // Required for PostgresException
using System.Diagnostics.CodeAnalysis; // Required for NotNullWhen

namespace ProyexApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CommentsController : ControllerBase
{
    private readonly ProyexDbContext _context;
    private readonly IMapper _mapper;

    public CommentsController(ProyexDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    // GET: api/Comments
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CommentResponseDto>>> GetComments()
    {
        var commentDtos = await _context.Comments
            .ProjectTo<CommentResponseDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
        return Ok(commentDtos);
    }

    // GET: api/Comments/5
    [HttpGet("{id}")]
    public async Task<ActionResult<CommentResponseDto>> GetComment(int id)
    {
        var commentDto = await _context.Comments
            .Where(c => c.Id == id)
            .ProjectTo<CommentResponseDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        if (commentDto == null) return NotFound();

        return commentDto;
    }

    // PUT: api/Comments/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutComment(int id, CommentUpdateDto commentDto)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment == null) return NotFound();

        _mapper.Map(commentDto, comment);
        _context.Entry(comment).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Comments.Any(e => e.Id == id)) return NotFound();
            else throw;
        }
        catch (DbUpdateException ex)
        {
            if (HandleDbUpdateException(ex, out IActionResult? result)) return result!;
            throw;
        }

        return NoContent();
    }

    // POST: api/Comments
    [HttpPost]
    // CHANGED: From Task<ActionResult<CommentResponseDto>> to Task<IActionResult>
    public async Task<IActionResult> PostComment(CommentCreateDto commentDto)
    {
        var comment = _mapper.Map<Comment>(commentDto);
        comment.CreatedAt = DateTime.UtcNow;

        _context.Comments.Add(comment);
        
        try 
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (HandleDbUpdateException(ex, out IActionResult? result)) return result!;
            throw;
        }

        var responseDto = _mapper.Map<CommentResponseDto>(comment);
        return CreatedAtAction(nameof(GetComment), new { id = comment.Id }, responseDto);
    }

    // DELETE: api/Comments/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment == null) return NotFound();

        _context.Comments.Remove(comment);
        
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
            // 23503: Foreign Key Violation
            if (pgEx.SqlState == "23503")
            {
                if (pgEx.ConstraintName == "comments_task_id_fkey")
                    result = BadRequest(new { error = "The specified Task ID does not exist." });
                else if (pgEx.ConstraintName == "comments_user_id_fkey")
                    result = BadRequest(new { error = "The specified User ID does not exist." });
                else if (pgEx.ConstraintName == "comments_parent_comment_id_fkey")
                    result = BadRequest(new { error = "The specified Parent Comment ID does not exist." });
                else
                    result = Conflict(new { error = "Operation failed due to a database constraint.", detail = pgEx.Detail });
                
                return true;
            }
        }
        return false;
    }
}