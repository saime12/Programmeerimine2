using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System;

namespace KooliProjekt.Application.Features.ProjectTasks
{
    public class ListProjectTasksQuery : IRequest<OperationResult<PagedResult<ProjectTaskDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Title { get; set; }
        public int? ProjectId { get; set; }
        public bool? IsWithoutProject { get; set; }
        public DateTime? StartDateFrom { get; set; }
        public DateTime? StartDateTo { get; set; }
        public TimeSpan? EstimatedTimeFrom { get; set; }
        public TimeSpan? EstimatedTimeTo { get; set; }
        public bool? IsCompleted { get; set; }
        public decimal? MinimumFixedPrice { get; set; }
        public decimal? MaximumFixedPrice { get; set; }
        public bool? IsPriceUnset { get; set; }
    }
}
