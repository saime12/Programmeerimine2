namespace KooliProjekt.Application.Data.Repositories
{
    public class ProjectTaskRepository : BaseRepository<ProjectTask>, IProjectTaskRepository
    {
        public ProjectTaskRepository(ApplicationDbContext dbContext) : base(dbContext) { }
    }
}
