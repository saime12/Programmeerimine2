namespace KooliProjekt.Application.Data.Repositories
{
    public class WorkLogRepository : BaseRepository<WorkLog>, IWorkLogRepository
    {
        public WorkLogRepository(ApplicationDbContext dbContext) : base(dbContext) { }
    }
}
