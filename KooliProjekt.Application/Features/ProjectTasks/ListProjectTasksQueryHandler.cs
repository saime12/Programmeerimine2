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

namespace KooliProjekt.Application.Features.ProjectTasks
{
    internal class ListProjectTasksQueryHandler : IRequestHandler<ListProjectTasksQuery, OperationResult<PagedResult<ProjectTaskDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListProjectTasksQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<ProjectTaskDto>>> Handle(ListProjectTasksQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<ProjectTaskDto>>(PagedResult<ProjectTaskDto>.Empty(
                ListQueryFilterRules.NormalizePageSize(request.PageSize)));

            if (ListQueryFilterRules.IsNonPositive(request.ProjectId) ||
                ListQueryFilterRules.HasInvalidDateRange(request.StartDateFrom, request.StartDateTo) ||
                ListQueryFilterRules.HasInvalidRange(request.EstimatedTimeFrom, request.EstimatedTimeTo) ||
                ListQueryFilterRules.HasInvalidRange(request.MinimumFixedPrice, request.MaximumFixedPrice))
            {
                return response;
            }
            if (request.IsWithoutProject == true && request.ProjectId.HasValue ||
                request.IsPriceUnset == true && (request.MinimumFixedPrice.HasValue || request.MaximumFixedPrice.HasValue))
            {
                return response;
            }

            var query = _unitOfWork.ProjectTasks.Query().AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(request.Title))
            {
                var title = request.Title.Trim();
                query = query.Where(item => item.Title.Contains(title));
            }
            if (request.ProjectId.HasValue)
            {
                query = query.Where(item => item.ProjectId == request.ProjectId.Value);
            }
            if (request.IsWithoutProject.HasValue)
            {
                query = request.IsWithoutProject.Value
                    ? query.Where(item => item.ProjectId == null)
                    : query.Where(item => item.ProjectId != null);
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
            if (request.EstimatedTimeFrom.HasValue)
            {
                query = query.Where(item => item.EstimatedTime >= request.EstimatedTimeFrom.Value);
            }
            if (request.EstimatedTimeTo.HasValue)
            {
                query = query.Where(item => item.EstimatedTime <= request.EstimatedTimeTo.Value);
            }
            if (request.IsCompleted.HasValue)
            {
                query = query.Where(item => item.IsCompleted == request.IsCompleted.Value);
            }
            if (request.MinimumFixedPrice.HasValue)
            {
                query = query.Where(item => item.FixedPrice >= request.MinimumFixedPrice.Value);
            }
            if (request.MaximumFixedPrice.HasValue)
            {
                query = query.Where(item => item.FixedPrice <= request.MaximumFixedPrice.Value);
            }
            if (request.IsPriceUnset.HasValue)
            {
                query = request.IsPriceUnset.Value
                    ? query.Where(item => item.FixedPrice == null)
                    : query.Where(item => item.FixedPrice != null);
            }

            var page = await _unitOfWork.ProjectTasks.ListAsync(
                query.OrderByDescending(item => item.Id), request.Page, request.PageSize, cancellationToken);
            response.Value = page.Map(item => new ProjectTaskDto
                {
                    Id = item.Id,
                    Title = item.Title, StartDate = item.StartDate, EstimatedTime = item.EstimatedTime, Description = item.Description, IsCompleted = item.IsCompleted, FixedPrice = item.FixedPrice
                });

            return response;
        }
    }
}
