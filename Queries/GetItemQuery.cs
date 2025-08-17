using MediatR;

namespace CQRSProject.Queries
{
    // Query
    public record GetItemQuery(string Name) : IRequest<string>;

    // Handler
    public class GetItemQueryHandler : IRequestHandler<GetItemQuery, string>
    {
        public Task<string> Handle(GetItemQuery request, CancellationToken cancellationToken)
        {
            // Simulate item retrieval
            return Task.FromResult($"Item: {request.Name}");
        }
    }
}
