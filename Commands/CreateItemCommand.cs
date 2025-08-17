using MediatR;

namespace CQRSProject.Commands
{
    // Command
    public record CreateItemCommand(string Name) : IRequest<string>;

    // Handler
    public class CreateItemCommandHandler : IRequestHandler<CreateItemCommand, string>
    {
        public Task<string> Handle(CreateItemCommand request, CancellationToken cancellationToken)
        {
            // Simulate item creation
            return Task.FromResult($"Item '{request.Name}' created.");
        }
    }
}
