using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.ProjectTasks
{
    public class SaveProjectTaskCommandHandler : IRequestHandler<SaveProjectTaskCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveProjectTaskCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveProjectTaskCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int>();
            ProjectTask entity;

            if (request.Id > 0)
            {
                entity = await _unitOfWork.ProjectTasks.Query().FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);
                if (entity == null)
                {
                    result.AddError("Kirjet ei leitud.");
                    return result;
                }
            }
            else
            {
                entity = new ProjectTask();
                await _unitOfWork.ProjectTasks.AddAsync(entity, cancellationToken);
            }

            entity.Title = request.Title;
            entity.StartDate = request.StartDate;
            entity.EstimatedTime = request.EstimatedTime;
            entity.Description = request.Description;
            entity.IsCompleted = request.IsCompleted;
            entity.FixedPrice = request.FixedPrice;
            if (request.ProjectId.HasValue && !await _unitOfWork.Projects.Query().AnyAsync(project => project.Id == request.ProjectId.Value, cancellationToken))
            {
                result.AddError("Valitud projekti ei leitud.");
                return result;
            }
            entity.ProjectId = request.ProjectId;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            result.Value = entity.Id;
            return result;
        }
    }
}
