using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System;

namespace KooliProjekt.Application.Features.WorkLogs
{
    public class ListWorkLogsQuery : IRequest<OperationResult<PagedResult<WorkLogDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int? UserId { get; set; }
        public int? ProjectTaskId { get; set; }
        public bool? IsUnassignedUser { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public double? MinimumTimeSpent { get; set; }
        public double? MaximumTimeSpent { get; set; }
        public string Description { get; set; }
    }
}
