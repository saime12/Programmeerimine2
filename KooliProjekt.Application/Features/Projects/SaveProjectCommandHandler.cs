using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Projects
{
    public class SaveProjectCommandHandler : IRequestHandler<SaveProjectCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveProjectCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveProjectCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int>();
            Project entity;

            if (request.Id > 0)
            {
                entity = await _unitOfWork.Projects.Query().FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);
                if (entity == null)
                {
                    result.AddError("Kirjet ei leitud.");
                    return result;
                }
            }
            else
            {
                entity = new Project();
                await _unitOfWork.Projects.AddAsync(entity, cancellationToken);
            }

            entity.ProjectName = request.ProjectName;
            entity.StartDate = request.StartDate;
            entity.DeadLine = request.DeadLine;
            entity.Budget = request.Budget;
            entity.HourlyRate = request.HourlyRate;
            if (request.OwnerUserId.HasValue && !await _unitOfWork.Users.Query().AnyAsync(user => user.Id == request.OwnerUserId.Value, cancellationToken))
            {
                result.AddError("Valitud kasutajat ei leitud.");
                return result;
            }
            entity.OwnerUserId = request.OwnerUserId;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            result.Value = entity.Id;
            return result;
        }
    }
}
