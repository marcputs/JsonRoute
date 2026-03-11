using JsonRoute;
using Microsoft.AspNetCore.Routing.Patterns;
using Microsoft.Extensions.Primitives;

namespace Samples.MinimalWebApi.Endpoints;

public class HtmlEndpointDatasource : EndpointDataSource
{
    public override IChangeToken GetChangeToken() => new CancellationChangeToken(CancellationToken.None);

    private readonly List<Endpoint> _endpoints = [];
    public override IReadOnlyList<Endpoint> Endpoints => _endpoints;

    public HtmlEndpointDatasource()
    {
        var pattern = RoutePatternFactory.Parse("/{name}");
        _endpoints.Add(CreateHtmlEndpoint(pattern));
    }

    private Endpoint CreateHtmlEndpoint(RoutePattern pattern)
    {
        var builder = new RouteEndpointBuilder(HelloFromHtmlHandler, pattern, 1);
        builder.DisplayName = "hello-from-html";
        builder.ForbidAcceptJsonHeader();
        return builder.Build();
    }

    private static Task HelloFromHtmlHandler(HttpContext context)
    {
        var name = context.Request.RouteValues["name"] ?? "World";
        var result = Results.Content($"Hello from HTML, {name}!", "text/html");
        return result.ExecuteAsync(context);
    }
}