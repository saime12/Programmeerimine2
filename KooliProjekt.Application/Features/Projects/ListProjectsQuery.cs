using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System;

namespace KooliProjekt.Application.Features.Projects
{
    public class ListProjectsQuery : IRequest<OperationResult<PagedResult<ProjectDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string ProjectName { get; set; }
        public int? OwnerUserId { get; set; }
        public bool? IsUnassigned { get; set; }
        public DateTime? StartDateFrom { get; set; }
        public DateTime? StartDateTo { get; set; }
        public DateTime? DeadlineFrom { get; set; }
        public DateTime? DeadlineTo { get; set; }
        public decimal? MinimumBudget { get; set; }
        public decimal? MaximumBudget { get; set; }
        public decimal? MinimumHourlyRate { get; set; }
        public decimal? MaximumHourlyRate { get; set; }
        public bool? IsEmpty { get; set; }
    }
}
