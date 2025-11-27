using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyexApi.Models;
using ProyexApi.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Npgsql; // Needed to access the specific PostgreSQL error details
using System.Diagnostics.CodeAnalysis; // Needed for NotNullWhen attribute

namespace ProyexApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly ProyexDbContext _context;
    private readonly IMapper _mapper;

    public UsersController(ProyexDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    // GET: api/Users (Returns DTO list)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetUsers()
    {
        // Use ProjectTo to fetch only the fields needed for the DTO
        var userDtos = await _context.Users
            .ProjectTo<UserResponseDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return Ok(userDtos);
    }

    // GET: api/Users/5 (Returns DTO)
    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponseDto>> GetUser(int id)
    {
        // Use ProjectTo again, as it's more efficient than fetching the whole entity
        var userDto = await _context.Users
            .Where(u => u.Id == id)
            .ProjectTo<UserResponseDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        if (userDto == null) return NotFound();

        return userDto;
    }

    // PUT: api/Users/5 (Accepts Update DTO)
    [HttpPut("{id}")]
    public async Task<IActionResult> PutUser(int id, UserUpdateDto userDto)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        // Map DTO to the existing entity instance
        _mapper.Map(userDto, user);

        _context.Entry(user).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Users.Any(e => e.Id == id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }
        // Handle unique constraint violations on UPDATE (PUT)
        catch (DbUpdateException ex)
        {
            if (HandlePostgresUniqueConstraintViolation(ex, out IActionResult? result))
            {
                // Returns 409 Conflict if unique constraint is violated
                return result!;
            }
            throw; // Re-throw other unexpected database errors
        }

        return NoContent();
    }

    // POST: api/Users (Accepts Create DTO)
    // FIX: Changed the return type to Task<IActionResult> to allow returning 4xx errors
    [HttpPost]
    public async Task<IActionResult> PostUser([FromBody] UserCreateDto userDto)
    {
        // Map DTO to Entity
        var user = _mapper.Map<User>(userDto);

        // Set server-side fields
        user.CreatedAt = DateTime.UtcNow;
        user.LastLogin = DateTime.UtcNow;

        _context.Users.Add(user);

        try
        {
            await _context.SaveChangesAsync();
        }
        // Handle unique constraint violations on CREATE (POST)
        catch (DbUpdateException ex)
        {
            if (HandlePostgresUniqueConstraintViolation(ex, out IActionResult? result))
            {
                // Returns 409 Conflict if unique constraint is violated
                return result!;
            }
            throw; // Re-throw other unexpected database errors
        }

        // Map the saved Entity back to a DTO for the response
        var responseDto = _mapper.Map<UserResponseDto>(user);

        // Return 201 Created
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, responseDto);
    }

    // DELETE: api/Users/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        _context.Users.Remove(user);

        try
        {
            await _context.SaveChangesAsync();
        }
        // Handle foreign key constraint violations on DELETE
        catch (DbUpdateException ex)
        {
            // PostgreSQL Error Code '23503' means 'foreign_key_violation'
            if (ex.InnerException is PostgresException pgEx && pgEx.SqlState == "23503")
            {
                // Return 409 Conflict because the user is still a dependency
                return Conflict(new { error = $"Cannot delete user because they are still referenced by other data (e.g., as an owner of a project or group). Constraint: {pgEx.ConstraintName}" });
            }
            throw; // Re-throw other unexpected database errors
        }

        return NoContent();
    }

    // 🔨 HELPER METHOD to check for unique constraint errors
    // FIX: Made 'result' nullable (IActionResult?) and added NotNullWhen attribute.
    private bool HandlePostgresUniqueConstraintViolation(DbUpdateException ex, [NotNullWhen(true)] out IActionResult? result)
    {
        result = null;
        if (ex.InnerException is PostgresException pgEx && pgEx.SqlState == "23505")
        {
            // PostgreSQL Error Code '23505' means 'unique_violation'
            switch (pgEx.ConstraintName)
            {
                case "users_username_key":
                    result = Conflict(new { error = "Username already exists. Please choose a different one." });
                    return true;
                case "users_email_key":
                    result = Conflict(new { error = "Email already exists. Please use a different email address." });
                    return true;
                case "users_pkey":
                    result = BadRequest(new { error = "A user with this ID already exists." });
                    return true;
            }
        }
        return false;
    }

    [HttpGet("search")]
    public async Task<ActionResult<UserSecretDto>> GetUserByEmail([FromQuery] string email)
    {
        var user = await _context.Users
            .Where(u => u.Email == email)
            .Select(u => new UserSecretDto(
                u.Id,
                u.Username,
                u.Email,
                u.PasswordHash, // 👈 This is the secret sauce needed for login
                u.Role,
                u.Avatar
            ))
            .FirstOrDefaultAsync();

        if (user == null) return NotFound();

        return Ok(user);
    }
}