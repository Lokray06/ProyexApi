using System.ComponentModel.DataAnnotations;
using ProyexApi.Models;
using TaskStatus = ProyexApi.Models.TaskStatus; // For Enums

namespace ProyexApi.Dtos;

// ===================================
// USER DTOs
// ===================================

/// <summary>
/// DTO for creating a new user (Input).
/// Excludes Id, CreatedAt, LastLogin (set by server) and all navigation collections.
/// </summary>
public record UserCreateDto(
    [Required] string Username,
    [Required, EmailAddress] string Email,
    [Required] string PasswordHash, // In a real app, this would be 'Password' and hashed in the controller
    string? FirstName,
    string? LastName,
    string? Avatar,
    UserRole Role = UserRole.Worker
);

/// <summary>
/// DTO for updating an existing user (Input).
/// </summary>
public record UserUpdateDto(
    string? FirstName,
    string? LastName,
    string? Avatar,
    UserRole? Role
);

/// <summary>
/// DTO for returning user details (Output).
/// Excludes password hash and all recursive navigation collections.
/// </summary>
public record UserResponseDto(
    int Id,
    string Username,
    string Email,
    UserRole Role,
    string? FirstName,
    string? LastName,
    DateTime CreatedAt,
    DateTime? LastLogin,
    string? Avatar
);

public record UserSecretDto(
    int Id,
    string Username,
    string Email,
    string PasswordHash, // The "dumb" API just hands this over
    UserRole Role,
    byte[]? Avatar
);

// ===================================
// PROJECT DTOs
// ===================================

/// <summary>
/// DTO for creating a new project (Input).
/// </summary>
public record ProjectCreateDto(
    [Required] string Name,
    string? Description,
    [Required] DateTime StartDate,
    DateTime? DueDate,
    [Required] int OwnerId,
    int? OwningGroupId,
    ProjectStatus Status = ProjectStatus.Active,
    Visibility Visibility = Visibility.Private
);

/// <summary>
/// DTO for updating an existing project (Input).
/// </summary>
public record ProjectUpdateDto(
    string? Name,
    string? Description,
    DateTime? StartDate,
    DateTime? DueDate,
    ProjectStatus? Status,
    Priority? Priority,
    Visibility? Visibility,
    int? OwningGroupId
);

/// <summary>
/// DTO for returning project details (Output).
/// Includes only basic FKs, no recursive collections.
/// </summary>
public record ProjectResponseDto(
    int Id,
    string Name,
    string? Description,
    DateTime StartDate,
    DateTime? DueDate,
    ProjectStatus Status,
    Priority Priority,
    Visibility Visibility,
    DateTime CreatedAt,
    int OwnerId,
    int? OwningGroupId
);

// ===================================
// TASK DTOs
// ===================================

/// <summary>
/// DTO for creating a new task (Input).
/// </summary>
public record TaskCreateDto(
    [Required] string Title,
    string? Description,
    [Required] int ProjectId,
    int? AssignedToUserId,
    DateTime? DueDate,
    TaskStatus Status = TaskStatus.PendingAssignment,
    Priority Priority = Priority.Medium
);

/// <summary>
/// DTO for updating an existing task (Input).
/// </summary>
public record TaskUpdateDto(
    string? Title,
    string? Description,
    TaskStatus? Status,
    Priority? Priority,
    int? AssignedToUserId,
    DateTime? DueDate
);

/// <summary>
/// DTO for returning task details (Output).
/// </summary>
public record TaskResponseDto(
    int Id,
    string Title,
    string? Description,
    TaskStatus Status,
    Priority Priority,
    DateTime? DueDate,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    int ProjectId,
    int? AssignedToUserId
);

// ===================================
// GROUP DTOs
// ===================================

/// <summary>
/// DTO for creating a new group (Input).
/// </summary>
public record GroupCreateDto(
    [Required] string Name,
    [Required] int OwnerId,
    GroupType Type = GroupType.Organization
);

/// <summary>
/// DTO for updating an existing group (Input).
/// </summary>
public record GroupUpdateDto(
    string? Name,
    GroupType? Type
);

/// <summary>
/// DTO for returning group details (Output).
/// </summary>
public record GroupResponseDto(
    int Id,
    string Name,
    GroupType Type,
    DateTime CreatedAt,
    int OwnerId
);

// ===================================
// COMMENT DTOs
// ===================================

/// <summary>
/// DTO for creating a new comment (Input).
/// </summary>
public record CommentCreateDto(
    [Required] string Content,
    [Required] int TaskId,
    [Required] int UserId,
    int? ParentCommentId
);

/// <summary>
/// DTO for updating an existing comment (Input).
/// </summary>
public record CommentUpdateDto(
    [Required] string Content
);

/// <summary>
/// DTO for returning comment details (Output).
/// </summary>
public record CommentResponseDto(
    int Id,
    string Content,
    DateTime CreatedAt,
    int TaskId,
    int UserId,
    int? ParentCommentId
);