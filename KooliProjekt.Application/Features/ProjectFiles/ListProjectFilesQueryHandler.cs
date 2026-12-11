using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.ProjectFiles
{
    internal class ListProjectFilesQueryHandler : IRequestHandler<ListProjectFilesQuery, OperationResult<PagedResult<ProjectFileDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListProjectFilesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<ProjectFileDto>>> Handle(ListProjectFilesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<ProjectFileDto>>(PagedResult<ProjectFileDto>.Empty(
                ListQueryFilterRules.NormalizePageSize(request.PageSize)));
            if (ListQueryFilterRules.HasInvalidDateRange(request.UploadedFrom, request.UploadedTo) ||
                request.IsPathEmpty == true && !string.IsNullOrWhiteSpace(request.FilePath))
            {
                return response;
            }

            var query = _unitOfWork.ProjectFiles.Query().AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(request.FileName))
            {
                var name = request.FileName.Trim();
                query = query.Where(item => item.FileName.Contains(name));
            }
            if (!string.IsNullOrWhiteSpace(request.FilePath))
            {
                var path = request.FilePath.Trim();
                query = query.Where(item => item.FilePath.Contains(path));
            }
            if (!string.IsNullOrWhiteSpace(request.FileExtension))
            {
                var extension = request.FileExtension.Trim().TrimStart('.');
                query = query.Where(item => item.FileName.EndsWith("." + extension));
            }
            if (request.IsPathEmpty.HasValue)
            {
                query = request.IsPathEmpty.Value
                    ? query.Where(item => string.IsNullOrEmpty(item.FilePath))
                    : query.Where(item => !string.IsNullOrEmpty(item.FilePath));
            }
            if (request.UploadedFrom.HasValue)
            {
                var from = request.UploadedFrom.Value.Date;
                query = query.Where(item => item.UploadTime >= from);
            }
            if (request.UploadedTo.HasValue)
            {
                var to = request.UploadedTo.Value.Date.AddDays(1);
                query = query.Where(item => item.UploadTime < to);
            }

            var page = await _unitOfWork.ProjectFiles.ListAsync(
                query.OrderByDescending(item => item.Id), request.Page, request.PageSize, cancellationToken);
            response.Value = page.Map(item => new ProjectFileDto
                {
                    Id = item.Id,
                    FileName = item.FileName, FilePath = item.FilePath, UploadTime = item.UploadTime
                });

            return response;
        }
    }
}
