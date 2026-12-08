using TBot.Core.RequestManagement.Interfaces;

namespace TBot.Client.Services.HttpRequests;

// ReSharper disable once InconsistentNaming
public class TBotRequestService(HttpClient httpClient) : IRequestService
{
    public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken = default)
    {
        return httpClient.SendAsync(request, cancellationToken);
    }
}
