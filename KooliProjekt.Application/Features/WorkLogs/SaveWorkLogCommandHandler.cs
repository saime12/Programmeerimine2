using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.WorkLogs
{
    public class SaveWorkLogCommandHandler : IRequestHandler<SaveWorkLogCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveWorkLogCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveWorkLogCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int>();
            WorkLog entity;

            if (request.Id > 0)
            {
                entity = await _unitOfWork.WorkLogs.Query().FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);
                if (entity == null)
                {
                    result.AddError("Kirjet ei leitud.");
                    return result;
                }
            }
            else
            {
                entity = new WorkLog();
                await _unitOfWork.WorkLogs.AddAsync(entity, cancellationToken);
            }

            entity.Date = request.Date;
            entity.TimeSpent = request.TimeSpent;
            entity.Description = request.Description;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            result.Value = entity.Id;
            return result;
        }
    }
}
