using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;

namespace KooliProjekt.Application.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;

        public UnitOfWork(
            ApplicationDbContext dbContext,
            IProjectRepository projects,
            IProjectTaskRepository projectTasks,
            IProjectFileRepository projectFiles,
            IUserRepository users,
            IWorkLogRepository workLogs)
        {
            _dbContext = dbContext;
            Projects = projects;
            ProjectTasks = projectTasks;
            ProjectFiles = projectFiles;
            Users = users;
            WorkLogs = workLogs;
        }

        public IProjectRepository Projects { get; }
        public IProjectTaskRepository ProjectTasks { get; }
        public IProjectFileRepository ProjectFiles { get; }
        public IUserRepository Users { get; }
        public IWorkLogRepository WorkLogs { get; }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            _dbContext.SaveChangesAsync(cancellationToken);

        public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default) =>
            _dbContext.Database.BeginTransactionAsync(cancellationToken);

        public Task CommitTransactionAsync(CancellationToken cancellationToken = default) =>
            _dbContext.Database.CommitTransactionAsync(cancellationToken);

        public Task RollbackTransactionAsync(CancellationToken cancellationToken = default) =>
            _dbContext.Database.RollbackTransactionAsync(cancellationToken);
    }
}
