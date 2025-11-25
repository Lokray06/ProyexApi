namespace ProyexApi.Models
{
    public partial class ProjectPermission
    {
        public int UserId { get; set; }
        public int ProjectId { get; set; }
        public UserRole ProjectRole { get; set; } = UserRole.Worker;

        public virtual User User { get; set; } = null!;
        public virtual Project Project { get; set; } = null!;
    }
}