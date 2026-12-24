namespace RestaurantPOS.Client.Services;

public sealed class BranchApiRoutingHandler(IMobileApiEndpoints endpoints) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        ApplyBase(request, endpoints.BranchApiBaseUrl);
        return base.SendAsync(request, cancellationToken);
    }

    private static void ApplyBase(HttpRequestMessage request, string baseUrl)
    {
        var root = new Uri(baseUrl.TrimEnd('/') + "/");
        request.RequestUri = request.RequestUri is null
            ? root
            : new Uri(root, request.RequestUri);
    }
}

public sealed class CloudApiRoutingHandler(IMobileApiEndpoints endpoints) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        ApplyBase(request, endpoints.CloudApiBaseUrl);
        return base.SendAsync(request, cancellationToken);
    }

    private static void ApplyBase(HttpRequestMessage request, string baseUrl)
    {
        var root = new Uri(baseUrl.TrimEnd('/') + "/");
        request.RequestUri = request.RequestUri is null
            ? root
            : new Uri(root, request.RequestUri);
    }
}