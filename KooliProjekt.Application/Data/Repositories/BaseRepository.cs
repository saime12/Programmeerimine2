using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public abstract class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
    {
        protected ApplicationDbContext DbContext { get; }

        protected BaseRepository(ApplicationDbContext dbContext)
        {
            DbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        public virtual IQueryable<TEntity> Query() => DbContext.Set<TEntity>();

        public virtual async Task<TEntity> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await DbContext.Set<TEntity>().FindAsync(new object[] { id }, cancellationToken);
        }

        public virtual async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            await DbContext.Set<TEntity>().AddAsync(entity, cancellationToken);
        }

        public virtual void Remove(TEntity entity) => DbContext.Set<TEntity>().Remove(entity);

        public virtual Task<PagedResult<TEntity>> ListAsync(int page, int pageSize, CancellationToken cancellationToken = default)
        {
            return ListAsync(Query(), page, pageSize, cancellationToken);
        }

        public virtual Task<PagedResult<TEntity>> ListAsync(IQueryable<TEntity> query, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            return query.GetPagedAsync(page, pageSize, cancellationToken);
        }
    }
}
