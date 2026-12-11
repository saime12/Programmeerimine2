using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Users
{
    internal class ListUsersQueryHandler : IRequestHandler<ListUsersQuery, OperationResult<PagedResult<UserDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListUsersQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<UserDto>>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<UserDto>>(PagedResult<UserDto>.Empty(
                ListQueryFilterRules.NormalizePageSize(request.PageSize)));
            var query = _dbContext.Users.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(item => item.Name.Contains(name));
            }
            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                var email = request.Email.Trim();
                query = query.Where(item => item.Email.Contains(email));
            }
            if (request.IsAdmin.HasValue)
            {
                query = query.Where(item => item.IsAdmin == request.IsAdmin.Value);
            }
            if (request.HasWorkLogs.HasValue)
            {
                query = request.HasWorkLogs.Value
                    ? query.Where(user => _dbContext.WorkLogs.Any(log => log.UserId == user.Id))
                    : query.Where(user => !_dbContext.WorkLogs.Any(log => log.UserId == user.Id));
            }

            response.Value = await query
                .AsNoTracking()
                .OrderByDescending(item => item.Id)
                .Select(item => new UserDto
                {
                    Id = item.Id,
                    Name = item.Name, Email = item.Email
                })
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            return response;
        }
    }
}
