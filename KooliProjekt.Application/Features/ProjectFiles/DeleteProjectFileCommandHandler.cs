
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.ProjectFiles
{
    public class DeleteProjectFileCommandHandler :
        IRequestHandler<DeleteProjectFileCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileClient _fileClient;

        public DeleteProjectFileCommandHandler(
            IUnitOfWork unitOfWork,
            IFileClient fileClient)
        {
            _unitOfWork = unitOfWork;
            _fileClient = fileClient;
        }

        public async Task<OperationResult> Handle(
            DeleteProjectFileCommand request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var entity = await _unitOfWork.ProjectFiles.Query()
                .FirstOrDefaultAsync(
                    item => item.Id == request.Id,
                    cancellationToken);

            if (entity == null)
            {
                result.AddError("Faili ei leitud.");
                return result;
            }

            await _fileClient.Delete(entity.FilePath);

            _unitOfWork.ProjectFiles.Remove(entity);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
