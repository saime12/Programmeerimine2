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

namespace KooliProjekt.Application.Features.Projects
{
    internal class ListProjectsQueryHandler : IRequestHandler<ListProjectsQuery, OperationResult<PagedResult<ProjectDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListProjectsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<ProjectDto>>> Handle(ListProjectsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<ProjectDto>>(PagedResult<ProjectDto>.Empty(
                ListQueryFilterRules.NormalizePageSize(request.PageSize)));

            if (ListQueryFilterRules.IsNonPositive(request.OwnerUserId) ||
                ListQueryFilterRules.HasInvalidDateRange(request.StartDateFrom, request.StartDateTo) ||
                ListQueryFilterRules.HasInvalidDateRange(request.DeadlineFrom, request.DeadlineTo) ||
                ListQueryFilterRules.HasInvalidRange(request.MinimumBudget, request.MaximumBudget) ||
                ListQueryFilterRules.HasInvalidRange(request.MinimumHourlyRate, request.MaximumHourlyRate))
            {
                return response;
            }

            if (request.IsUnassigned == true && request.OwnerUserId.HasValue)
            {
                return response;
            }

            var query = _unitOfWork.Projects.Query().AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(request.ProjectName))
            {
                var name = request.ProjectName.Trim();
                query = query.Where(item => item.ProjectName.Contains(name));
            }
            if (request.OwnerUserId.HasValue)
            {
                query = query.Where(item => item.OwnerUserId == request.OwnerUserId.Value);
            }
            if (request.IsUnassigned.HasValue)
            {
                query = request.IsUnassigned.Value
                    ? query.Where(item => item.OwnerUserId == null)
                    : query.Where(item => item.OwnerUserId != null);
            }
            if (request.StartDateFrom.HasValue)
            {
                var from = request.StartDateFrom.Value.Date;
                query = query.Where(item => item.StartDate >= from);
            }
            if (request.StartDateTo.HasValue)
            {
                var to = request.StartDateTo.Value.Date.AddDays(1);
                query = query.Where(item => item.StartDate < to);
            }
            if (request.DeadlineFrom.HasValue)
            {
                var from = request.DeadlineFrom.Value.Date;
                query = query.Where(item => item.DeadLine >= from);
            }
            if (request.DeadlineTo.HasValue)
            {
                var to = request.DeadlineTo.Value.Date.AddDays(1);
                query = query.Where(item => item.DeadLine < to);
            }
            if (request.MinimumBudget.HasValue)
            {
                query = query.Where(item => item.Budget >= request.MinimumBudget.Value);
            }
            if (request.MaximumBudget.HasValue)
            {
                query = query.Where(item => item.Budget <= request.MaximumBudget.Value);
            }
            if (request.MinimumHourlyRate.HasValue)
            {
                query = query.Where(item => item.HourlyRate >= request.MinimumHourlyRate.Value);
            }
            if (request.MaximumHourlyRate.HasValue)
            {
                query = query.Where(item => item.HourlyRate <= request.MaximumHourlyRate.Value);
            }
            if (request.IsEmpty.HasValue)
            {
                query = request.IsEmpty.Value
                    ? query.Where(item => !item.Tasks.Any())
                    : query.Where(item => item.Tasks.Any());
            }

            var page = await _unitOfWork.Projects.ListAsync(
                query.OrderByDescending(item => item.Id), request.Page, request.PageSize, cancellationToken);
            response.Value = page.Map(item => new ProjectDto
                {
                    Id = item.Id,
                    ProjectName = item.ProjectName, StartDate = item.StartDate, DeadLine = item.DeadLine, Budget = item.Budget, HourlyRate = item.HourlyRate
                });

            return response;
        }
    }
}
