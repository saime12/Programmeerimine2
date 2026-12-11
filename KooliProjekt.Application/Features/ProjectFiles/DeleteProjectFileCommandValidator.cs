
using FluentValidation;
using KooliProjekt.Application.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.ProjectFiles
{
    public class DeleteProjectFileCommandValidator
        : AbstractValidator<DeleteProjectFileCommand>
    {
        public DeleteProjectFileCommandValidator(
            IProjectFileRepository projectFiles)
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Faili ID peab olema suurem kui 0.")
                .MustAsync(async (id, cancellationToken) =>
                    await projectFiles.Query().AnyAsync(
                        file => file.Id == id,
                        cancellationToken))
                .WithMessage("Sellist faili ei leitud.");
        }
    }
}
