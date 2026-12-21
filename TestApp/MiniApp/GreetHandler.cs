using TBot.Core.MiniApps;
using TBot.Core.MiniApps.Results;

namespace TestApp.MiniApp;

public class GreetHandler : MiniAppHandlerBase<GreetRequest>
{
    protected override Task<MiniAppResult> HandleAsync(GreetRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) {
            return Task.FromResult(Fail("name_required", "Name cannot be empty"));
        }

        return Task.FromResult(Ok(new { Text = $"Hello, {request.Name}!", UserId }));
    }
}
