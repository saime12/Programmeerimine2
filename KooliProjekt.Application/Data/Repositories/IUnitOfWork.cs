using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUnitOfWork
    {
        IProjectRepository Projects { get; }
        IProjectTaskRepository ProjectTasks { get; }
        IProjectFileRepository ProjectFiles { get; }
        IUserRepository Users { get; }
        IWorkLogRepository WorkLogs { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    }
}
