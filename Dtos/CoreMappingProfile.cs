using AutoMapper;
using ProyexApi.Models;
using ProyexApi.Dtos;
using Task = ProyexApi.Models.Task;

namespace ProyexApi.MappingProfiles;

public class CoreMappingProfile : Profile
{
    public CoreMappingProfile()
    {
        // ----------------------------------------------------
        // USER MAPPINGS
        // ----------------------------------------------------

        // Input: UserCreateDto -> User Entity
        CreateMap<UserCreateDto, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            // Set server-side fields to be managed in controller, not mapped from input
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.LastLogin, opt => opt.Ignore())
            // Ignore recursive collections (THE FIX for huge Swagger schemas)
            .ForMember(dest => dest.Comments, opt => opt.Ignore())
            .ForMember(dest => dest.Groups, opt => opt.Ignore())
            .ForMember(dest => dest.Projects, opt => opt.Ignore())
            .ForMember(dest => dest.Tasks, opt => opt.Ignore())
            .ForMember(dest => dest.UserProjects, opt => opt.Ignore())
            .ForMember(dest => dest.GroupsNavigation, opt => opt.Ignore())
            .ForMember(dest => dest.ProjectsNavigation, opt => opt.Ignore())
            .ForMember(dest => dest.ProjectPermissions, opt => opt.Ignore());
            //.ForMember(dest => dest.InverseParentComment, opt => opt.Ignore()); // For Comment.User

        // Input: UserUpdateDto -> User Entity (Only map non-null values for update)
        CreateMap<UserUpdateDto, User>()
            .ForMember(dest => dest.Role, opt => opt.Condition(src => src.Role.HasValue))
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

        // Output: User Entity -> UserResponseDto
        CreateMap<User, UserResponseDto>();

        // ----------------------------------------------------
        // PROJECT MAPPINGS
        // ----------------------------------------------------

        // Input: ProjectCreateDto -> Project Entity
        CreateMap<ProjectCreateDto, Project>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            // Ignore collections
            .ForMember(dest => dest.Tasks, opt => opt.Ignore())
            .ForMember(dest => dest.UserProjects, opt => opt.Ignore())
            .ForMember(dest => dest.Users, opt => opt.Ignore())
            .ForMember(dest => dest.ProjectPermissions, opt => opt.Ignore())
            .ForMember(dest => dest.Owner, opt => opt.Ignore())
            .ForMember(dest => dest.OwningGroup, opt => opt.Ignore());

        // Input: ProjectUpdateDto -> Project Entity
        CreateMap<ProjectUpdateDto, Project>()
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

        // Output: Project Entity -> ProjectResponseDto
        CreateMap<Project, ProjectResponseDto>();

        // ----------------------------------------------------
        // TASK MAPPINGS
        // ----------------------------------------------------

        // Input: TaskCreateDto -> Task Entity
        CreateMap<TaskCreateDto, Task>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            // Ignore collections and complex navigation
            .ForMember(dest => dest.AssignedToUser, opt => opt.Ignore())
            .ForMember(dest => dest.Comments, opt => opt.Ignore())
            .ForMember(dest => dest.Project, opt => opt.Ignore())
            .ForMember(dest => dest.Tags, opt => opt.Ignore());

        // Input: TaskUpdateDto -> Task Entity
        CreateMap<TaskUpdateDto, Task>()
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

        // Output: Task Entity -> TaskResponseDto
        CreateMap<Task, TaskResponseDto>();

        // ----------------------------------------------------
        // GROUP MAPPINGS
        // ----------------------------------------------------

        // Input: GroupCreateDto -> Group Entity
        CreateMap<GroupCreateDto, Group>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            // Ignore collections and complex navigation
            .ForMember(dest => dest.Owner, opt => opt.Ignore())
            .ForMember(dest => dest.Projects, opt => opt.Ignore())
            .ForMember(dest => dest.Users, opt => opt.Ignore());

        // Input: GroupUpdateDto -> Group Entity
        CreateMap<GroupUpdateDto, Group>()
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

        // Output: Group Entity -> GroupResponseDto
        CreateMap<Group, GroupResponseDto>();

        // ----------------------------------------------------
        // COMMENT MAPPINGS
        // ----------------------------------------------------

        // Input: CommentCreateDto -> Comment Entity
        CreateMap<CommentCreateDto, Comment>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            // Ignore collections and complex navigation
            .ForMember(dest => dest.Task, opt => opt.Ignore())
            .ForMember(dest => dest.User, opt => opt.Ignore())
            .ForMember(dest => dest.InverseParentComment, opt => opt.Ignore())
            .ForMember(dest => dest.ParentComment, opt => opt.Ignore());

        // Input: CommentUpdateDto -> Comment Entity
        CreateMap<CommentUpdateDto, Comment>()
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

        // Output: Comment Entity -> CommentResponseDto
        CreateMap<Comment, CommentResponseDto>();
    }
}