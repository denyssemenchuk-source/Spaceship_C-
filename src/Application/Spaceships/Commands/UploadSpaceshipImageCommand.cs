using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Spaceships.Exceptions;
using Domain.Spaceships;
using LanguageExt;
using MediatR;

namespace Application.Spaceships.Commands;

public record UploadSpaceshipImageCommand : IRequest<Either<SpaceshipException, Attachment>>
{
    public required Guid SpaceshipId { get; init; }
    public required string OriginalName { get; init; }
    public required long Length { get; init; }
    public required Stream Content { get; init; }
}

public class UploadSpaceshipImageCommandHandler(ISpaceshipRepository spaceships, IFileStorage fileStorage)
    : IRequestHandler<UploadSpaceshipImageCommand, Either<SpaceshipException, Attachment>>
{
    public async Task<Either<SpaceshipException, Attachment>> Handle(UploadSpaceshipImageCommand request, CancellationToken cancellationToken)
    {
        var spaceshipId = new SpaceshipId(request.SpaceshipId);

        try
        {
            var existing = await spaceships.GetById(spaceshipId, cancellationToken);

            return await existing.Match(
                spaceship => StoreImage(spaceship, request, cancellationToken),
                () => Task.FromResult<Either<SpaceshipException, Attachment>>(new SpaceshipNotFoundException(spaceshipId)));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return new SpaceshipUnhandledException(spaceshipId, exception);
        }
    }

    private async Task<Either<SpaceshipException, Attachment>> StoreImage(
        Spaceship spaceship,
        UploadSpaceshipImageCommand request,
        CancellationToken cancellationToken)
    {
        // 1. create the attachment record, 2. store the file at {spaceshipId}/{attachmentId}{extension}
        var attachment = Attachment.New(AttachmentId.New(), spaceship.Id, request.OriginalName);
        await spaceships.AddAttachment(attachment, cancellationToken);

        try
        {
            await fileStorage.SaveAsync(attachment.StoragePath, request.Content, cancellationToken);
        }
        catch
        {
            // do not leave an attachment record pointing to a file that was never stored
            await spaceships.DeleteAttachment(attachment, CancellationToken.None);
            throw;
        }

        return attachment;
    }
}
