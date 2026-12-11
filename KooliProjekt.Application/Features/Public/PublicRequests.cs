using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Authentication;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class RegisterPublicUserCommand : IRequest<OperationResult<int>>
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class GetMyProfileQuery : IRequest<OperationResult<UserDto>> { }

    public class UpdateMyProfileCommand : IRequest<OperationResult<int>>
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }

    public class ListPublicProjectsQuery : IRequest<OperationResult<PagedResult<ProjectDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string ProjectName { get; set; }
        public DateTime? StartDateFrom { get; set; }
        public DateTime? StartDateTo { get; set; }
        public DateTime? DeadlineFrom { get; set; }
        public DateTime? DeadlineTo { get; set; }
        public decimal? MinimumBudget { get; set; }
        public decimal? MaximumBudget { get; set; }
        public bool? IsEmpty { get; set; }
    }

    public class ListMyProjectTasksQuery : IRequest<OperationResult<PagedResult<ProjectTaskDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Title { get; set; }
        public int? ProjectId { get; set; }
        public DateTime? StartDateFrom { get; set; }
        public DateTime? StartDateTo { get; set; }
        public TimeSpan? EstimatedTimeFrom { get; set; }
        public TimeSpan? EstimatedTimeTo { get; set; }
        public bool? IsCompleted { get; set; }
        public decimal? MinimumFixedPrice { get; set; }
        public decimal? MaximumFixedPrice { get; set; }
        public bool? IsPriceUnset { get; set; }
    }

    public class ListMyWorkLogsQuery : IRequest<OperationResult<PagedResult<WorkLogDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Description { get; set; }
        public int? ProjectTaskId { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public double? MinimumTimeSpent { get; set; }
        public double? MaximumTimeSpent { get; set; }
    }

    public class CreateMyWorkLogCommand : IRequest<OperationResult<int>>
    {
        public int ProjectTaskId { get; set; }
        public DateTime Date { get; set; }
        public double TimeSpent { get; set; }
        public string Description { get; set; }
    }

    internal static class PublicUser
    {
        public static int RequiredId(IUserProvider userProvider)
        {
            var id = userProvider.UserId();
            if (!id.HasValue) throw new UnauthorizedAccessException("Sisselogimine on nõutav.");
            return id.Value;
        }
    }

    internal class RegisterPublicUserHandler : IRequestHandler<RegisterPublicUserCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public RegisterPublicUserHandler(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }
        public async Task<OperationResult<int>> Handle(RegisterPublicUserCommand request, CancellationToken ct)
        {
            var result = new OperationResult<int>();
            var name = request.Name?.Trim();
            var email = request.Email?.Trim();
            if (string.IsNullOrWhiteSpace(name) || name.Length > 100 ||
                string.IsNullOrWhiteSpace(email) || email.Length > 100 ||
                string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
                return result.AddError("Nimi ja e-post on kohustuslikud ning parool peab olema vähemalt 8 märki.");
            if (await _unitOfWork.Users.Query().AnyAsync(x => x.Email == email, ct))
                return result.AddError("Selline e-posti aadress on juba kasutusel.");
            var user = new User { Name = name, Email = email, Password = PasswordHelper.Hash(request.Password), IsAdmin = false };
            await _unitOfWork.Users.AddAsync(user, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            result.Value = user.Id;
            return result;
        }
    }

    internal class GetMyProfileHandler : IRequestHandler<GetMyProfileQuery, OperationResult<UserDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _user;
        public GetMyProfileHandler(IUnitOfWork unitOfWork, IUserProvider user) { _unitOfWork = unitOfWork; _user = user; }
        public async Task<OperationResult<UserDto>> Handle(GetMyProfileQuery request, CancellationToken ct)
        {
            var id = PublicUser.RequiredId(_user);
            var value = await _unitOfWork.Users.Query().AsNoTracking().Where(x => x.Id == id)
                .Select(x => new UserDto { Id = x.Id, Name = x.Name, Email = x.Email }).FirstOrDefaultAsync(ct);
            return new OperationResult<UserDto>(value);
        }
    }

    internal class UpdateMyProfileHandler : IRequestHandler<UpdateMyProfileCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _user;
        public UpdateMyProfileHandler(IUnitOfWork unitOfWork, IUserProvider user) { _unitOfWork = unitOfWork; _user = user; }
        public async Task<OperationResult<int>> Handle(UpdateMyProfileCommand request, CancellationToken ct)
        {
            var id = PublicUser.RequiredId(_user);
            var result = new OperationResult<int>();
            var name = request.Name?.Trim();
            var email = request.Email?.Trim();
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
                return result.AddError("Nimi ja e-post on kohustuslikud.");
            var duplicate = await _unitOfWork.Users.Query().AnyAsync(x => x.Email == email && x.Id != id, ct);
            if (duplicate) return result.AddError("Selline e-posti aadress on juba kasutusel.");
            var user = await _unitOfWork.Users.Query().FirstOrDefaultAsync(x => x.Id == id, ct);
            if (user == null) return result.AddError("Kasutajat ei leitud.");
            user.Name = name; user.Email = email;
            await _unitOfWork.SaveChangesAsync(ct); result.Value = id; return result;
        }
    }

    internal class ListPublicProjectsHandler : IRequestHandler<ListPublicProjectsQuery, OperationResult<PagedResult<ProjectDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _user;
        public ListPublicProjectsHandler(IUnitOfWork unitOfWork, IUserProvider user) { _unitOfWork = unitOfWork; _user = user; }
        public async Task<OperationResult<PagedResult<ProjectDto>>> Handle(ListPublicProjectsQuery request, CancellationToken ct)
        {
            var userId = PublicUser.RequiredId(_user);
            var result = new OperationResult<PagedResult<ProjectDto>>(PagedResult<ProjectDto>.Empty(
                ListQueryFilterRules.NormalizePageSize(request.PageSize)));
            if (ListQueryFilterRules.HasInvalidDateRange(request.StartDateFrom, request.StartDateTo) ||
                ListQueryFilterRules.HasInvalidDateRange(request.DeadlineFrom, request.DeadlineTo) ||
                ListQueryFilterRules.HasInvalidRange(request.MinimumBudget, request.MaximumBudget))
            {
                return result;
            }

            var query = _unitOfWork.Projects.Query().AsNoTracking().Where(x => x.OwnerUserId == userId);
            if (!string.IsNullOrWhiteSpace(request.ProjectName))
            {
                var name = request.ProjectName.Trim();
                query = query.Where(item => item.ProjectName.Contains(name));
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
            if (request.IsEmpty.HasValue)
            {
                query = request.IsEmpty.Value
                    ? query.Where(item => !item.Tasks.Any())
                    : query.Where(item => item.Tasks.Any());
            }

            var page = await _unitOfWork.Projects.ListAsync(query.OrderBy(x => x.ProjectName), request.Page, request.PageSize, ct);
            result.Value = page.Map(x => new ProjectDto
            { Id = x.Id, ProjectName = x.ProjectName, StartDate = x.StartDate, DeadLine = x.DeadLine, Budget = x.Budget, HourlyRate = x.HourlyRate });
            return result;
        }
    }

    internal class ListMyWorkLogsHandler : IRequestHandler<ListMyWorkLogsQuery, OperationResult<PagedResult<WorkLogDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _user;
        public ListMyWorkLogsHandler(IUnitOfWork unitOfWork, IUserProvider user) { _unitOfWork = unitOfWork; _user = user; }
        public async Task<OperationResult<PagedResult<WorkLogDto>>> Handle(ListMyWorkLogsQuery request, CancellationToken ct)
        {
            var id = PublicUser.RequiredId(_user);
            var result = new OperationResult<PagedResult<WorkLogDto>>(PagedResult<WorkLogDto>.Empty(
                ListQueryFilterRules.NormalizePageSize(request.PageSize)));
            if (ListQueryFilterRules.IsNonPositive(request.ProjectTaskId) ||
                ListQueryFilterRules.HasInvalidDateRange(request.DateFrom, request.DateTo) ||
                ListQueryFilterRules.HasInvalidRange(request.MinimumTimeSpent, request.MaximumTimeSpent) ||
                request.MaximumTimeSpent.HasValue && request.MaximumTimeSpent.Value < 0)
            {
                return result;
            }

            var query = _unitOfWork.WorkLogs.Query().AsNoTracking().Where(x => x.UserId == id);
            if (request.ProjectTaskId.HasValue)
            {
                query = query.Where(item => item.ProjectTaskId == request.ProjectTaskId.Value);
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

            var page = await _unitOfWork.WorkLogs.ListAsync(query.OrderByDescending(x => x.Date), request.Page, request.PageSize, ct);
            result.Value = page.Map(x => new WorkLogDto { Id = x.Id, Date = x.Date, TimeSpent = x.TimeSpent, Description = x.Description });
            return result;
        }
    }

    internal class ListMyProjectTasksHandler : IRequestHandler<ListMyProjectTasksQuery, OperationResult<PagedResult<ProjectTaskDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _user;
        public ListMyProjectTasksHandler(IUnitOfWork unitOfWork, IUserProvider user) { _unitOfWork = unitOfWork; _user = user; }
        public async Task<OperationResult<PagedResult<ProjectTaskDto>>> Handle(ListMyProjectTasksQuery request, CancellationToken ct)
        {
            var userId = PublicUser.RequiredId(_user);
            var result = new OperationResult<PagedResult<ProjectTaskDto>>(PagedResult<ProjectTaskDto>.Empty(
                ListQueryFilterRules.NormalizePageSize(request.PageSize)));
            if (ListQueryFilterRules.IsNonPositive(request.ProjectId) ||
                ListQueryFilterRules.HasInvalidDateRange(request.StartDateFrom, request.StartDateTo) ||
                ListQueryFilterRules.HasInvalidRange(request.EstimatedTimeFrom, request.EstimatedTimeTo) ||
                ListQueryFilterRules.HasInvalidRange(request.MinimumFixedPrice, request.MaximumFixedPrice) ||
                request.IsPriceUnset == true && (request.MinimumFixedPrice.HasValue || request.MaximumFixedPrice.HasValue))
            {
                return result;
            }

            var query = _unitOfWork.ProjectTasks.Query().AsNoTracking().Where(task => task.Project.OwnerUserId == userId);
            if (!string.IsNullOrWhiteSpace(request.Title))
            {
                var title = request.Title.Trim();
                query = query.Where(task => task.Title.Contains(title));
            }
            if (request.ProjectId.HasValue)
            {
                query = query.Where(task => task.ProjectId == request.ProjectId.Value);
            }
            if (request.StartDateFrom.HasValue)
            {
                var from = request.StartDateFrom.Value.Date;
                query = query.Where(task => task.StartDate >= from);
            }
            if (request.StartDateTo.HasValue)
            {
                var to = request.StartDateTo.Value.Date.AddDays(1);
                query = query.Where(task => task.StartDate < to);
            }
            if (request.EstimatedTimeFrom.HasValue)
            {
                query = query.Where(task => task.EstimatedTime >= request.EstimatedTimeFrom.Value);
            }
            if (request.EstimatedTimeTo.HasValue)
            {
                query = query.Where(task => task.EstimatedTime <= request.EstimatedTimeTo.Value);
            }
            if (request.IsCompleted.HasValue)
            {
                query = query.Where(task => task.IsCompleted == request.IsCompleted.Value);
            }
            if (request.MinimumFixedPrice.HasValue)
            {
                query = query.Where(task => task.FixedPrice >= request.MinimumFixedPrice.Value);
            }
            if (request.MaximumFixedPrice.HasValue)
            {
                query = query.Where(task => task.FixedPrice <= request.MaximumFixedPrice.Value);
            }
            if (request.IsPriceUnset.HasValue)
            {
                query = request.IsPriceUnset.Value
                    ? query.Where(task => task.FixedPrice == null)
                    : query.Where(task => task.FixedPrice != null);
            }

            var page = await _unitOfWork.ProjectTasks.ListAsync(query.OrderBy(task => task.StartDate), request.Page, request.PageSize, ct);
            result.Value = page.Map(task => new ProjectTaskDto
                {
                    Id = task.Id,
                    ProjectId = task.ProjectId,
                    Title = task.Title,
                    StartDate = task.StartDate,
                    EstimatedTime = task.EstimatedTime,
                    Description = task.Description,
                    IsCompleted = task.IsCompleted,
                    FixedPrice = task.FixedPrice
                });
            return result;
        }
    }

    internal class CreateMyWorkLogHandler : IRequestHandler<CreateMyWorkLogCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _user;
        public CreateMyWorkLogHandler(IUnitOfWork unitOfWork, IUserProvider user) { _unitOfWork = unitOfWork; _user = user; }
        public async Task<OperationResult<int>> Handle(CreateMyWorkLogCommand request, CancellationToken ct)
        {
            var id = PublicUser.RequiredId(_user); var result = new OperationResult<int>();
            if (request.TimeSpent <= 0 || request.TimeSpent > 24 || string.IsNullOrWhiteSpace(request.Description))
                return result.AddError("Töötund peab olema vahemikus 0 kuni 24 ja kirjeldus on kohustuslik.");
            var taskBelongsToUser = await _unitOfWork.ProjectTasks.Query().AnyAsync(task => task.Id == request.ProjectTaskId &&
                task.Project.OwnerUserId == id, ct);
            if (!taskBelongsToUser)
                return result.AddError("Ülesannet ei leitud või see ei kuulu sinu projektile.");
            var log = new WorkLog { UserId = id, ProjectTaskId = request.ProjectTaskId, Date = request.Date == default ? DateTime.UtcNow : request.Date,
                TimeSpent = request.TimeSpent, Description = request.Description.Trim() };
            await _unitOfWork.WorkLogs.AddAsync(log, ct); await _unitOfWork.SaveChangesAsync(ct); result.Value = log.Id; return result;
        }
    }
}
