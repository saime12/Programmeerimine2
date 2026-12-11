using System.Threading.Tasks;
using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace KooliProjekt.WebAPI.Controllers
{
    [Authorize]
    public class PublicController : ApiControllerBase
    {
        private readonly IMediator _mediator;
        public PublicController(IMediator mediator) { _mediator = mediator; }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterPublicUserCommand command) => Result(await _mediator.Send(command));

        [HttpGet("profile")]
        public async Task<IActionResult> MyProfile() => Result(await _mediator.Send(new GetMyProfileQuery()));

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateMyProfileCommand command) => Result(await _mediator.Send(command));

        [HttpGet("projects")]
        public async Task<IActionResult> Projects([FromQuery] int page = 1, [FromQuery] int pageSize = 10) =>
            Result(await _mediator.Send(new ListPublicProjectsQuery { Page = page, PageSize = pageSize }));

        [HttpGet("my-tasks")]
        public async Task<IActionResult> MyTasks([FromQuery] int page = 1, [FromQuery] int pageSize = 10) =>
            Result(await _mediator.Send(new ListMyProjectTasksQuery { Page = page, PageSize = pageSize }));

        [HttpGet("my-work-logs")]
        public async Task<IActionResult> MyWorkLogs([FromQuery] int page = 1, [FromQuery] int pageSize = 10) =>
            Result(await _mediator.Send(new ListMyWorkLogsQuery { Page = page, PageSize = pageSize }));

        [HttpPost("my-work-logs")]
        public async Task<IActionResult> AddWorkLog([FromBody] CreateMyWorkLogCommand command) => Result(await _mediator.Send(command));
    }
}
