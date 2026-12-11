using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.WorkLogs
{
    public class DeleteWorkLogCommandHandler : IRequestHandler<DeleteWorkLogCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteWorkLogCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(DeleteWorkLogCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var entity = await _unitOfWork.WorkLogs.Query().FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);
            if (entity == null)
            {
                result.AddError("Kirjet ei leitud.");
                return result;
            }

            _unitOfWork.WorkLogs.Remove(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}
