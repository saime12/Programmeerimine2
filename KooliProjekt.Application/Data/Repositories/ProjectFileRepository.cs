namespace KooliProjekt.Application.Data.Repositories
{
    public class ProjectFileRepository : BaseRepository<ProjectFile>, IProjectFileRepository
    {
        public ProjectFileRepository(ApplicationDbContext dbContext) : base(dbContext) { }
    }
}
