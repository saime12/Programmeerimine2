using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.WorkLogs
{
    internal class ListWorkLogsQueryHandler : IRequestHandler<ListWorkLogsQuery, OperationResult<PagedResult<WorkLogDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListWorkLogsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<WorkLogDto>>> Handle(ListWorkLogsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<WorkLogDto>>(PagedResult<WorkLogDto>.Empty(
                ListQueryFilterRules.NormalizePageSize(request.PageSize)));
            if (ListQueryFilterRules.IsNonPositive(request.UserId) ||
                ListQueryFilterRules.IsNonPositive(request.ProjectTaskId) ||
                ListQueryFilterRules.HasInvalidDateRange(request.DateFrom, request.DateTo) ||
                ListQueryFilterRules.HasInvalidRange(request.MinimumTimeSpent, request.MaximumTimeSpent) ||
                request.MaximumTimeSpent.HasValue && request.MaximumTimeSpent.Value < 0 ||
                request.IsUnassignedUser == true && request.UserId.HasValue)
            {
                return response;
            }

            var query = _unitOfWork.WorkLogs.Query().AsNoTracking().AsQueryable();
            if (request.UserId.HasValue)
            {
                query = query.Where(item => item.UserId == request.UserId.Value);
            }
            if (request.ProjectTaskId.HasValue)
            {
                query = query.Where(item => item.ProjectTaskId == request.ProjectTaskId.Value);
            }
            if (request.IsUnassignedUser.HasValue)
            {
                query = request.IsUnassignedUser.Value
                    ? query.Where(item => item.UserId == null)
                    : query.Where(item => item.UserId != null);
            }
            if (request.DateFrom.HasValue)
            {
                var from = request.DateFrom.Value.Date;
                query = query.Where(item => item.Date >= from);
            }
            if (request.DateTo.HasValue)
            {
                var to = request.DateTo.Value.Date.AddDays(1);
                query = query.Where(item => item.Date < to);
            }
            if (request.MinimumTimeSpent.HasValue)
            {
                query = query.Where(item => item.TimeSpent >= request.MinimumTimeSpent.Value);
            }
            if (request.MaximumTimeSpent.HasValue)
            {
                query = query.Where(item => item.TimeSpent <= request.MaximumTimeSpent.Value);
            }
            if (!string.IsNullOrWhiteSpace(request.Description))
            {
                var description = request.Description.Trim();
                query = query.Where(item => item.Description.Contains(description));
            }

            var page = await _unitOfWork.WorkLogs.ListAsync(
                query.OrderByDescending(item => item.Id), request.Page, request.PageSize, cancellationToken);
            response.Value = page.Map(item => new WorkLogDto
                {
                    Id = item.Id,
                    Date = item.Date, TimeSpent = item.TimeSpent, Description = item.Description
                });

            return response;
        }
    }
}
