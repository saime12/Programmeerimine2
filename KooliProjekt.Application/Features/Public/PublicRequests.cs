using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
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
    }

    public class ListMyProjectTasksQuery : IRequest<OperationResult<PagedResult<ProjectTaskDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class ListMyWorkLogsQuery : IRequest<OperationResult<PagedResult<WorkLogDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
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
        private readonly ApplicationDbContext _db;
        public RegisterPublicUserHandler(ApplicationDbContext db) { _db = db; }
        public async Task<OperationResult<int>> Handle(RegisterPublicUserCommand request, CancellationToken ct)
        {
            var result = new OperationResult<int>();
            var name = request.Name?.Trim();
            var email = request.Email?.Trim();
            if (string.IsNullOrWhiteSpace(name) || name.Length > 100 ||
                string.IsNullOrWhiteSpace(email) || email.Length > 100 ||
                string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
                return result.AddError("Nimi ja e-post on kohustuslikud ning parool peab olema vähemalt 8 märki.");
            if (await _db.Users.AnyAsync(x => x.Email == email, ct))
                return result.AddError("Selline e-posti aadress on juba kasutusel.");
            var user = new User { Name = name, Email = email, Password = PasswordHelper.Hash(request.Password), IsAdmin = false };
            _db.Users.Add(user);
            await _db.SaveChangesAsync(ct);
            result.Value = user.Id;
            return result;
        }
    }

    internal class GetMyProfileHandler : IRequestHandler<GetMyProfileQuery, OperationResult<UserDto>>
    {
        private readonly ApplicationDbContext _db;
        private readonly IUserProvider _user;
        public GetMyProfileHandler(ApplicationDbContext db, IUserProvider user) { _db = db; _user = user; }
        public async Task<OperationResult<UserDto>> Handle(GetMyProfileQuery request, CancellationToken ct)
        {
            var id = PublicUser.RequiredId(_user);
            var value = await _db.Users.AsNoTracking().Where(x => x.Id == id)
                .Select(x => new UserDto { Id = x.Id, Name = x.Name, Email = x.Email }).FirstOrDefaultAsync(ct);
            return new OperationResult<UserDto>(value);
        }
    }

    internal class UpdateMyProfileHandler : IRequestHandler<UpdateMyProfileCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _db;
        private readonly IUserProvider _user;
        public UpdateMyProfileHandler(ApplicationDbContext db, IUserProvider user) { _db = db; _user = user; }
        public async Task<OperationResult<int>> Handle(UpdateMyProfileCommand request, CancellationToken ct)
        {
            var id = PublicUser.RequiredId(_user);
            var result = new OperationResult<int>();
            var name = request.Name?.Trim();
            var email = request.Email?.Trim();
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
                return result.AddError("Nimi ja e-post on kohustuslikud.");
            var duplicate = await _db.Users.AnyAsync(x => x.Email == email && x.Id != id, ct);
            if (duplicate) return result.AddError("Selline e-posti aadress on juba kasutusel.");
            var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (user == null) return result.AddError("Kasutajat ei leitud.");
            user.Name = name; user.Email = email;
            await _db.SaveChangesAsync(ct); result.Value = id; return result;
        }
    }

    internal class ListPublicProjectsHandler : IRequestHandler<ListPublicProjectsQuery, OperationResult<PagedResult<ProjectDto>>>
    {
        private readonly ApplicationDbContext _db;
        private readonly IUserProvider _user;
        public ListPublicProjectsHandler(ApplicationDbContext db, IUserProvider user) { _db = db; _user = user; }
        public async Task<OperationResult<PagedResult<ProjectDto>>> Handle(ListPublicProjectsQuery request, CancellationToken ct)
        {
            var userId = PublicUser.RequiredId(_user);
            var query = _db.Projects.AsNoTracking().Where(x => x.OwnerUserId == userId).OrderBy(x => x.ProjectName).Select(x => new ProjectDto
            { Id = x.Id, ProjectName = x.ProjectName, StartDate = x.StartDate, DeadLine = x.DeadLine, Budget = x.Budget, HourlyRate = x.HourlyRate });
            return new OperationResult<PagedResult<ProjectDto>>(await query.GetPagedAsync(request.Page, request.PageSize, ct));
        }
    }

    internal class ListMyWorkLogsHandler : IRequestHandler<ListMyWorkLogsQuery, OperationResult<PagedResult<WorkLogDto>>>
    {
        private readonly ApplicationDbContext _db;
        private readonly IUserProvider _user;
        public ListMyWorkLogsHandler(ApplicationDbContext db, IUserProvider user) { _db = db; _user = user; }
        public async Task<OperationResult<PagedResult<WorkLogDto>>> Handle(ListMyWorkLogsQuery request, CancellationToken ct)
        {
            var id = PublicUser.RequiredId(_user);
            var query = _db.WorkLogs.AsNoTracking().Where(x => x.UserId == id).OrderByDescending(x => x.Date)
                .Select(x => new WorkLogDto { Id = x.Id, Date = x.Date, TimeSpent = x.TimeSpent, Description = x.Description });
            return new OperationResult<PagedResult<WorkLogDto>>(await query.GetPagedAsync(request.Page, request.PageSize, ct));
        }
    }

    internal class ListMyProjectTasksHandler : IRequestHandler<ListMyProjectTasksQuery, OperationResult<PagedResult<ProjectTaskDto>>>
    {
        private readonly ApplicationDbContext _db;
        private readonly IUserProvider _user;
        public ListMyProjectTasksHandler(ApplicationDbContext db, IUserProvider user) { _db = db; _user = user; }
        public async Task<OperationResult<PagedResult<ProjectTaskDto>>> Handle(ListMyProjectTasksQuery request, CancellationToken ct)
        {
            var userId = PublicUser.RequiredId(_user);
            var query = _db.ProjectTasks.AsNoTracking()
                .Where(task => task.Project.OwnerUserId == userId)
                .OrderBy(task => task.StartDate)
                .Select(task => new ProjectTaskDto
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
            return new OperationResult<PagedResult<ProjectTaskDto>>(await query.GetPagedAsync(request.Page, request.PageSize, ct));
        }
    }

    internal class CreateMyWorkLogHandler : IRequestHandler<CreateMyWorkLogCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _db;
        private readonly IUserProvider _user;
        public CreateMyWorkLogHandler(ApplicationDbContext db, IUserProvider user) { _db = db; _user = user; }
        public async Task<OperationResult<int>> Handle(CreateMyWorkLogCommand request, CancellationToken ct)
        {
            var id = PublicUser.RequiredId(_user); var result = new OperationResult<int>();
            if (request.TimeSpent <= 0 || request.TimeSpent > 24 || string.IsNullOrWhiteSpace(request.Description))
                return result.AddError("Töötund peab olema vahemikus 0 kuni 24 ja kirjeldus on kohustuslik.");
            var taskBelongsToUser = await _db.ProjectTasks.AnyAsync(task => task.Id == request.ProjectTaskId &&
                task.Project.OwnerUserId == id, ct);
            if (!taskBelongsToUser)
                return result.AddError("Ülesannet ei leitud või see ei kuulu sinu projektile.");
            var log = new WorkLog { UserId = id, ProjectTaskId = request.ProjectTaskId, Date = request.Date == default ? DateTime.UtcNow : request.Date,
                TimeSpent = request.TimeSpent, Description = request.Description.Trim() };
            _db.WorkLogs.Add(log); await _db.SaveChangesAsync(ct); result.Value = log.Id; return result;
        }
    }
}
