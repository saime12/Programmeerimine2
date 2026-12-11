using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.ProjectFiles
{
    public class GetProjectFileQueryHandler : IRequestHandler<GetProjectFileQuery, OperationResult<ProjectFileDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetProjectFileQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<ProjectFileDto>> Handle(GetProjectFileQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<ProjectFileDto>();
            response.Value = await _unitOfWork.ProjectFiles.Query()
                .AsNoTracking()
                .Where(item => item.Id == request.Id)
                .Select(item => new ProjectFileDto
                {
                    Id = item.Id,
                    FileName = item.FileName, FilePath = item.FilePath, UploadTime = item.UploadTime
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
